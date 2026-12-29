import json
from bisect import bisect_right
from pkgutil import get_data
from BaseClasses import Item, ItemClassification, Location, LocationProgressType, Region
from worlds.AutoWorld import World
from Fill import FillError

GAME = "Can 'Em All"
BASE = 51339000
GROUPS = json.loads(get_data(__package__, "research.json"))
LIMITS = (1000, 50000, 1000000, 10000000)
# Four existing research items model the transitions between price bands.
MARKERS = ("Bat", "Pistol", "Ak 47", "Shotgun")
COSTS = {name: sorted(row[3] for row in rows) for name, rows in GROUPS.values()}
BANDS = {"Research " + row[1]: bisect_right(LIMITS, row[3])
         for _, rows in GROUPS.values() for row in rows}


class Research(Item):
    game = GAME


class Purchase(Location):
    game = GAME


class CanEmAllWorld(World):
    game = GAME
    item_name_to_id = {name: BASE + int(index) for index, (name, _) in GROUPS.items()}
    location_name_to_id = {"Research " + row[1]: BASE + row[0]
                           for _, rows in GROUPS.values() for row in rows}

    def create_regions(self):
        menu = Region("Menu", self.player, self.multiworld)
        self.multiworld.regions.append(menu)
        previous = menu
        for band in range(5):
            region = Region("Research Tier " + str(band + 1), self.player, self.multiworld)
            self.multiworld.regions.append(region)
            rule = None if not band else lambda state, m=MARKERS[band-1]: state.has(m, self.player)
            previous.connect(region, rule=rule)
            region.add_locations({name: code for name, code in self.location_name_to_id.items()
                                  if BANDS[name] == band}, Purchase)
            previous = region
        # The final purchase intentionally has no research requirements.
        goal = Purchase(self.player, "Buy Master Key", None, menu)
        menu.locations.append(goal)
        goal.place_locked_item(Research("Victory", ItemClassification.progression, None, self.player))

    def set_rules(self):
        self.multiworld.completion_condition[self.player] = lambda state: state.has("Victory", self.player)

    def create_item(self, name):
        kind = ItemClassification.progression if name in MARKERS else ItemClassification.useful
        return Research(name, kind, self.item_name_to_id[name], self.player)

    def create_items(self):
        self.multiworld.itempool.extend(self.create_item(name) for name, rows in GROUPS.values() for _ in rows)

    def fill_hook(self, progitempool, usefulitempool, filleritempool, fill_locations):
        # Keep one local marker per band, so even a solo seed has five sendable spheres.
        for band, name in enumerate(MARKERS):
            item = next((i for i in progitempool if i.player == self.player and i.name == name), None)
            if item is None:
                raise FillError(f"{GAME}: {name} must be available for tier generation.")
            choices = [loc for loc in fill_locations if loc.player == self.player
                       and BANDS.get(loc.name) == band and loc.item_rule(item)
                       and loc.progress_type != LocationProgressType.EXCLUDED]
            if not choices:
                raise FillError(f"{GAME}: no legal tier {band+1} marker for {name}.")
            loc = self.random.choice(choices)
            progitempool.remove(item)
            fill_locations.remove(loc)
            loc.place_locked_item(item)

    def finalize_multiworld(self):
        # Only shuffle useful items for this slot. No progression or foreign item moves.
        sphere = {}
        for number, locations in enumerate(self.multiworld.get_sendable_spheres(), 1):
            if not locations:
                break
            for loc in locations:
                if loc.item.player == self.player and loc.item.name in COSTS:
                    sphere[loc] = number
        slots = sorted((loc for loc in sphere if not loc.locked and not loc.item.advancement),
                       key=lambda loc: (loc.player, loc.name))
        self.random.shuffle(slots)
        slots.sort(key=lambda loc: sphere[loc])
        copies = {}
        ranked = []
        for loc in slots:
            item = loc.item
            costs = COSTS[item.name]
            index = copies.get(item.name, 0)
            copies[item.name] = index + 1
            target = 1 + bisect_right(LIMITS, costs[min(index, len(costs)-1)])
            minimum = 1 + bisect_right(LIMITS, costs[0])
            ranked.append((target, minimum, item))
        self.random.shuffle(ranked)
        ranked.sort(key=lambda row: row[0])
        # Mixed games can contribute unequal numbers of checks per sphere.
        # Prefer the exact tier, and enforce the minimum for every item family.
        assignment = {}
        for loc in slots:
            choice = next((i for i, (_, minimum, item) in enumerate(ranked)
                           if minimum <= sphere[loc] and loc.item_rule(item)), None)
            if choice is None:
                raise FillError(f"{GAME}: no legal research for {loc} in sphere {sphere[loc]}.")
            assignment[loc] = ranked.pop(choice)[2]
        for loc, item in assignment.items():
            loc.item = item
            item.location = loc
        for loc in self.multiworld.get_filled_locations():
            item = loc.item
            if item.player != self.player or item.name not in COSTS:
                continue
            minimum = 1 + bisect_right(LIMITS, COSTS[item.name][0])
            if loc not in sphere or sphere[loc] < minimum:
                raise FillError(f"{GAME}: {item.name} requires sphere {minimum} or later at {loc}.")

    def fill_slot_data(self):
        return {"schema": 1, "build": 26762380, "groups": {
            str(BASE + int(i)): [row[0] for row in rows] for i, (_, rows) in GROUPS.items()}}
