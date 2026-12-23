# One run of the video research

What one run of T162's loop does: a run reads one video (two if they are short and on
the same question), writes its note, and files its experiments. It works only in its
worktree, `C:/Users/Andrew/Development/boatgame-research`, on
`chore/T162-video-research`, and never in a builder's clone.

1. **Start.** Run no git; the curator keeps the worktree up to date.
2. **Pick the theme** in `ONTOLOGY.md` with the fewest notes in `notes/` (a note's
   file name starts with its theme). On a tie, take the next one in the table's order
   after the last run's theme.
3. **Find the video.** Search with the tools in `C:/Users/Andrew/Development/yt-venv`:
   `yt-venv/Scripts/yt-dlp --flat-playlist --print "%(id)s|%(view_count)s|%(duration)s|%(channel)s|%(title)s" "ytsearch15:<words>"`,
   two or three searches on the theme's words. For the three or four best-looking,
   `yt-dlp -j --skip-download https://youtu.be/<id>` gives `like_count`,
   `comment_count`, `upload_date` and `channel_follower_count`. Pick by
   `ONTOLOGY.md`'s "worth reading", and prefer a channel no note has read yet (a studio's
   talk or a conference over one more video of a channel already read). Skip any id already in `notes/` (grep for it).
4. **Read its transcript:**
   `yt-venv/Scripts/python -I -c "from youtube_transcript_api import YouTubeTranscriptApi as Y; import sys; [print(int(s.start), s.text) for s in Y().fetch(sys.argv[1])]" <id>`
   (with `languages=['en']` if needed). If it has none, take the next video.
5. **Read ours.** The theme's row names where ours lives; read that folder's
   `CLAUDE.md` and topic doc, enough to compare honestly, and the code where a claim
   rests on it. Check `notes/` and the open `experiment` issues
   (`gh issue list --label experiment --state all --limit 200`) so you don't repeat
   one.
6. **Write the note** at `notes/<theme>-<yyyy-mm-dd>-<short-name>.md`:
   - the title, the link, the channel, its numbers (views, likes, length, date), and why
     it was picked, then `- **Tags:** <id>, <id>`: the tags of `../ontology.json` the note
     talks of (add one to its area, saying so in the note, if nothing names the thing);
   - what it teaches, in plain words, a short paragraph a technique, with timestamps;
   - against ours: a line each **Ahead**, **Level**, **Behind** or **Not for us**, saying why;
   - the experiments it proposes (step 7), by their issue numbers.
7. **File one to three experiments**, only where we are behind or an idea is worth
   testing: `node tools/work/issues.mjs idea "<experiment: the question in a line>"`,
   then `gh issue edit <n> --add-label experiment --add-label <theme> --body-file <file>`
   (make the theme's label if it is missing: `gh label create <theme> --color c5def5`),
   where the body says: the question; what to build, small; how to see the answer (a
   picture against a photo or a reference frame, a measure, a play); the cost (S or M);
   the video and the note it came from, and a `Tags:` line of one to three tag ids (the
   curator copies them to the board: `node tools/work/experiments.mjs tag <issue> <ids>`). Don't file one that repeats an open
   experiment; add a comment to that one instead, naming the new video.
8. **Re-judge the tags the video touched** in `../ontology.json`: for each, its level (0 to 4,
   `ONTOLOGY.md`), its line of why, its evidence (add the note and the experiments) and
   `checked` (`read` once a note compared it). Change only those tags; then
   `node --test tools/work/ontology.test.mjs` must pass.
9. **Leave the commit to the curator.** Runs may overlap, so a run never runs git: it
   writes its note (a file no other run touches), any `ONTOLOGY.md` row and its tags' rows, and the
   curator commits the notes as the runs report. The curator's prompt may name the
   theme; then take that one instead of step 2's pick.
10. **Report** in a few lines: the theme, the video and its numbers, ahead and behind in
   a line each, the experiments filed with their tags, and each tag whose level changed.

Keep it cheap: one run is one video. Don't open the Editor or Unity, and don't touch
`C:/Users/Andrew/Development/boatgame`. Never put the user's name or email in a search
or a request.
