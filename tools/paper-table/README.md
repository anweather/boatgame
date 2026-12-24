# A paper prototype on a table in the browser

For friends who live apart: one of them opens the page and shares the screen in the call, and the kit lies there as it
would on a table. The first kit is P16, a new home (`docs/design/paper/P16-a-new-home.md`). The made page is one file with
nothing outside it, on the branch `pages/a-paper-table`, never merged.

```sh
node tools/paper-table/make.mjs                            # page/ into one file, out/index.html: open it in a browser
node tools/paper-table/make.mjs --publish "what changed"   # and on to pages/a-paper-table
node --test tools/paper-table/*.test.mjs                   # the words are the print's, the storms keep the signs' rule, the kit's written-out plays come to its sums
```

| File | What is in it |
|---|---|
| `page/kit.js` | the kit: pieces, storms, charts, cards, drawings and words, copied from the print; a test holds them to it word for word |
| `page/moves.js` | what can be done on the table, with no page: laying a piece, sailing, the storm's sweep, the sums, the text one sends |
| `page/table.js`, `page/table.css` | the table one sees and touches |

- **It keeps no rule** but paper's own: two pieces can't lie on one square. It counts the day's jobs and says whose is next,
  for a call has no hand to count on; it stops nobody at six.
- **Nothing is drawn by chance.** Storm 1 and storm 2 are the kit's. Storms 3 to 82 are every other storm the signs' rule
  allows, each always under the same number.
- **Hidden** means under the strip or face down, on the page. Somebody who reads the page's source can find it.
- **Kept** in the browser after every move. Where a browser refuses that, "Keep" copies the table as text and lays it out
  again.
