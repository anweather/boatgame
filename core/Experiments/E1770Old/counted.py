# Sets the counts of the islands today beside those worn (#1770): counted.py <today.tsv ...> -- <worn.tsv ...>, sums and worst cases, and every island that lost a landing, a home or its way to the view.
import csv, sys

def read(files):
    rows = {}
    for f in files:
        for r in csv.DictReader(open(f), delimiter='\t'):
            rows[(r['world'], r['key'])] = r
    return rows

at = sys.argv.index('--')
was, now = read(sys.argv[1:at]), read(sys.argv[at + 1:])
keys = [k for k in was if k in now]
print(f'{len(keys)} islands of {len(set(k[0] for k in keys))} worlds')
print('| | today | worn |\n|---|---|---|')
for name, said in (('landings', 'landings'), ('arc', 'degrees of shore one can land on'), ('sites', 'sites'), ('places', 'farmsteads, hamlets, villages'), ('homes', 'homes'), ('ways', 'ways'), ('waykm', 'km of ways'), ('sights', 'views reached by a way'), ('finds', 'finds at the ways\' ends'), ('flat', 'hectares flatter than 1 in 5'), ('lakes', 'lakes'), ('rivers', 'streams'), ('gorges', 'gorges with a bridge'), ('stays', 'islands worn round a gorge')):
    print(f'| {said} | {sum(float(was[k][name]) for k in keys):.0f} | {sum(float(now[k][name]) for k in keys):.0f} |')
for name, said in (('waysteep', 'a way\'s steepest 3 m'), ('trailsteep', 'the footpath\'s steepest')):
    a, b = (sorted(float(x[k][name]) for k in keys) for x in (was, now))
    print(f'| {said}: middle, one in ten, worst | {a[len(a)//2]:.2f}, {a[len(a)*9//10]:.2f}, {a[-1]:.2f} | {b[len(b)//2]:.2f}, {b[len(b)*9//10]:.2f}, {b[-1]:.2f} |')
print(f"| the top, share of today's | 1 | {sum(float(now[k]['top']) / max(1, float(was[k]['top'])) for k in keys) / len(keys):.2f} |")
print(f"| islands with a way to a view | {sum(float(was[k]['trail']) > 0 for k in keys)} | {sum(float(now[k]['trail']) > 0 for k in keys)} |")
print(f"| the view's height, m | {sum(float(was[k]['view']) for k in keys) / len(keys):.0f} | {sum(float(now[k]['view']) for k in keys) / len(keys):.0f} |")
for k in keys:
    a, b = was[k], now[k]
    lost = [f'{n} {a[n]} to {b[n]}' for n in ('landings', 'arc', 'places', 'homes', 'finds') if float(b[n]) < float(a[n])]
    if float(b['top']) < 0.75 * float(a['top']): lost.append(f"top {a['top']} to {b['top']}")
    if float(b['view']) < 0.6 * float(a['view']): lost.append(f"view {a['view']} to {b['view']}")
    if lost: print(' '.join(k), a['biome'], a['form'], a['radius'], a['peak'], '; '.join(lost))
