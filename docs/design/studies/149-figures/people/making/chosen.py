# The sixteen people the game has models of, by the names of their files: the first ten, and six of the crowd.
import folk, models

TEN = {'man': 'man', 'woman': 'woman', 'fisher': 'fisher', 'cook': 'cook', 'weaver': 'weaver', 'grower': 'grower', 'old-man': 'old man', 'old-woman': 'old woman', 'boy': 'boy', 'girl': 'girl'}
CROWD = {'ice-cutter': 'ice cutter in own clothes', 'sled-maker': 'sled maker', 'boatwright': 'boatwright', 'healer': 'healer', 'grower-south': 'grower in own clothes', 'child-3': 'child 3'}
MODELS = [*TEN, *CROWD]


def who(name):
    return folk.P[TEN[name]] if name in TEN else models.named()[CROWD[name]]
