"""Validate the playable chamber plans emitted by the Unity builder, not scene names."""
import json
from math import cos, sin, radians, hypot
from pathlib import Path
import sys


def read(path):
    rooms = {}
    with Path(path).open(errors='replace') as stream:
        for line in stream:
            if line.startswith('FREE_PLAN '):
                plan = json.loads(line[10:])
                rooms[plan['Number']] = plan
    return rooms


def plain_deck(room, unit):
    w, h = unit['Size']['x'], unit['Size']['y']
    if unit['Kind'] not in (0, 2) or w < .14 or h > w or abs(unit['Angle']) > .01:
        return False
    x = room['Width'] / 2 + 1000 * unit['Centre']['x']
    y = 300 + 1000 * unit['Centre']['y']
    for pad in room['Pads'][:room['Locks']]:
        ny = pad['normal']['y']
        if abs(ny) > .9 and abs(pad['x'] - x) < w * 500 + 1 and abs(pad['y'] - y - h * 500 * ny) < 2:
            return False
    return True


def stats(room):
    # FreeKind 0..2 are passive glass, coating and underside grip.
    return (room['Width'] * room['Height'],
            sum(plain_deck(room, u) for u in room['Units']),
            sum(u['Kind'] >= 3 for u in room['Units']) + len(room['Lasers']) + len(room['Flows']))


def inspect(room):
    n = room['Number']
    assert room['Locks'] == 3 and len(room['Stars']) == 3, n
    assert sum(u['Kind'] == 6 for u in room['Units']) <= 1, (n, 'packed wall state')
    beacon = room['Pads'][room['Beacon']]
    assert room['Beacon'] >= 3 and any(
        plain_deck(room, u) and abs(beacon['x'] - room['Width']/2 - 1000*u['Centre']['x']) < 1
        and abs(beacon['y'] - 300 - 1000*u['Centre']['y'] - 500*u['Size']['y']) < 1
        for u in room['Units']), (n, 'checkpoint needs a landing')
    for u in room['Units']:
        if u['Kind'] not in (0, 1, 2, 4, 5, 6):
            continue
        angle = radians(u['Angle'])
        for star in room['Stars']:
            x, y = (star[k]-u['Centre'][k] for k in 'xy')
            outside = hypot(max(0, abs(x*cos(angle)+y*sin(angle))-u['Size']['x']/2),
                            max(0, abs(y*cos(angle)-x*sin(angle))-u['Size']['y']/2))
            assert outside > .019, (n, 'star inside wall or closed gate', star)


def verify(rooms):
    assert set(rooms) == set(range(11, 51)), 'Missing FREE_PLAN records'
    data = {n: stats(p) for n, p in rooms.items()}
    previous = max(data[n][0] for n in range(11, 21))
    for n in range(21, 51):
        area, decks, count = data[n]
        assert area > previous, (n, 'area regression')
        if n >= 30:
            inspect(rooms[n])
            assert decks >= (10 if n >= 41 else 7), (n, 'few landings')
        if n in (30, 40, 50):
            assert count > max(data[k][2] for k in range(21, n)), (n, 'finale density')
            print(f'C{n}  {area / 1e6:.2f} m²  {decks} landings  {count} mechanisms')
        previous = area


if __name__ == '__main__':
    verify(read(sys.argv[1] if len(sys.argv)>1 else 'Artifacts/PetLifeUnity/build.log'))
