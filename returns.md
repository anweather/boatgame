# What a worker hands back

Every brief has a part named **Returns**. It says by name what comes back, so that nobody has to look for it.

## The page

- `page: none`: make no artifact at all. Pictures and the write-up say it.
- `page: <name>, optional`: make it only if walking or trying says more than pictures do. Say in `returns.json` why or why not.
- `page: <name>, required`: the round is not READY without it.

**One name is one page, for all rounds.** With a slug given, update that very artifact: `get_artifact` first, then `publish_files` with its slug and live version as `base_version`; keep its title. Never make a second one. If its `read` is `public`, `org` or `users`, send that as `shared_live` (for `public` also the exact `artifact_title`); a public page is seen by strangers the moment it goes up, so nothing about a person, nothing of the story's secrets.
With `slug: new`, create exactly one, private, with the title given in the brief and one word as `icon`. From then on that is its slug: every later push of yours updates it.
No other artifacts: a sheet, a plan, a chart belong in the page or in the write-up's folder.

**The page itself:** one file, opens at the best place, says in one line at its foot which round it is and its date, lists its places as buttons, W A S D to walk and drag to look. The first round may be rough; put it up as soon as one can walk in it, then update it after each piece that stands.
If the tools for artifacts are missing in your session, write `"slug": null` and the command that makes the file; the curator puts it up.

## returns.json

In the write-up's folder, written anew before each push that says READY:

```json
{
 "brief": 525,
 "branch": "feature/...",
 "ready": true,
 "page": { "name": "castle-island", "slug": "...", "url": "...", "version": "...", "make": "node tools/.../make.mjs", "says": "one plain line on what one does there" },
 "look": ["the three pictures to look at first"],
 "wrong": ["what is not right yet, worst first"],
 "next": ["what the game or the next round needs"],
 "ask": "one question for the user, or null"
}
```

`page` is null when there is none. The last message of your session names the page by its **name** and gives its link; it repeats nothing else at length.