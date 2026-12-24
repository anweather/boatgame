# A paper prototype on a table in the browser

For friends who live apart: one of them opens the page and shares the screen in the call, and the kit lies there as it
would on a table. Two kits: P16, a new home (`index.html`), and P2's sun board (`sun-board.html`; its chart holder opens the
same page on a screen of their own). Each made page is one file with nothing outside it, on the branch `pages/a-paper-table`,
never merged.

```sh
node tools/paper-table/make.mjs                            # page/ into out/index.html and out/sun-board.html: open them in a browser
node tools/paper-table/make.mjs --publish "what changed"   # and on to pages/a-paper-table
node --test tools/paper-table/*.test.mjs                   # the words are the print's, the storms keep the signs' rule, the kit's written-out plays come to its sums
```

| File | What is in it |
|---|---|
| `page/kit.js` | the kit: pieces, storms, charts, cards, drawings and words, copied from the print; a test holds them to it word for word |
| `page/moves.js` | what can be done on the table, with no page: laying a piece, sailing, the storm's sweep, the sums, the text one sends |
| `page/table.js`, `page/table.css` | the table one sees and touches |
| `page/sun-board-sums.js`, `page/sun-board.js`, `page/sun-board.css` | the sun board: its sums, its two sides (the crew's, the chart holder's) and its look; its drawings and rules are taken out of the print and `P2-crossing.md` as the page is made |
| `page/common.js`, `page/text.js` | what both tables share: the wood, the card, the rules at the edge, copying as text |

- **A new home keeps no rule** but paper's own: two pieces can't lie on one square. It counts the day's jobs and says whose is next,
  for a call has no hand to count on; it stops nobody at six.
- **Nothing is drawn by chance.** Storm 1 and storm 2 are the kit's. Storms 3 to 82 are every other storm the signs' rule
  allows, each always under the same number.
- **Hidden** means under the strip or face down, on the page. Somebody who reads the page's source can find it.
- **Kept** in the browser after every move. Where a browser refuses that, "Keep" copies the table as text and lays it out
  again.
