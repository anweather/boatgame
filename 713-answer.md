# 713: the words in the menus

31 December, 16:00. **The user again: "Also let's work on the text in the menus. It's confusing too."** So the words are half of this piece, and all of them: menus, first screen, questions, messages, the small lines that say what to do. (What the villagers say stays as it is: that is the game speaking.)

**How it should sound:** a good phone app in everyday American English. Not a tale. The rules:
1. Words everybody uses for the thing: *connection*, not "line"; *link expired*, not "shut"; *save*, not "keep"; *delete*, not "throw away"; *remove*, not "put out"; *page*, *phone*, *player*, *friend*.
2. Say what happened, then what to do. At most two short sentences, twelve words each.
3. A button is a verb and says what happens: "Leave game", not "Yes, take it off".
4. "You" and "your friend", never "one", "whoever", "they are out of reach". No "just now", "shall", "at the least", "is on its way".
5. One name for one thing everywhere: **shared world**, **my own world**, **invite**, **raft**, **dock**, **steer**, **sail**.

| Today | Wanted (make it better if you can) |
|---|---|
| What shall they call you? | Your name |
| Come in | Play |
| Go on | Continue |
| Nobody is there just now. Whoever comes will be in the same world. | No one else is playing right now. |
| Mia is there now. | Mia is playing now. |
| The world everybody comes to | Shared world |
| A world of my own / only who has its link comes there | Private world / Only friends you invite can join |
| Go to Joe, on the beach | Join Joe on the beach |
| Bring a friend | Invite a friend |
| Bring this world to another phone | Continue on another device |
| Say what you think | Send feedback |
| Shut the link | Turn off invite link |
| Do not show them to me / Show them again | Hide player / Show player |
| They should be put out | Vote to remove |
| Whoever has been here two minutes can say so. When enough do, two at the least, they are out for a day. | If two or more players vote, they're removed for a day. |
| Throw this world away / Yes, throw it away | Delete world / Delete |
| Take it off this list | Remove from list |
| Twelve worlds are the most here. Take one off the list first. | You can save 12 worlds. Delete one to make room. |
| This browser holds the way back to your worlds. If its memory is emptied they are lost to you, unless another phone of yours has them too. | Your worlds are saved in this browser. Clearing its data removes them. |
| The line to your friends is lost. It is being tried again. | Lost connection. Reconnecting… |
| The game did not come. Look at your line, and open the link again. | Couldn't load the game. Check your connection and try again. |
| There is no room on their raft just now. Another is here. | Their raft is full. You can use this one. |
| They are out of reach. You are where you last stood ashore. | Couldn't reach your friends. You're back where you last stood. |
| You were put out of this world. | You were removed from this world. |
| Some people here are played by a computer. | Some characters use AI. |
| Begin with the raft already made | Skip the intro |
| How fast is this phone? | Test my phone's speed |
| Back to the landing | Go back to the dock |

**Do them all:** a table of every sentence the page can show, before and now, in the write-up; the sentences in one file by themselves (`site/page/says.js` or the like), so that the next one who changes a word changes it once; a test that fails for the banned words of the rules and for a sentence shown from elsewhere. What must be said by law or for honesty (AI answers, what is sent to a company, what is counted) stays true and is not made smaller, only plainer.
**The strangers get the words too:** each message by itself, "What happened? What would you do now?", right or not, before and now.
If the words and the menu do not both fit by 18:30, the menu's own words first, and it goes live with those.

31 December, 16:20. `origin/stack/web-game-next-live` has one commit more (c69451888, the checks name what failed, the walk's tests run alone, the two tabs' test may take seven minutes). **Merge it before you end**, or the version cannot go on from the live one.
