// The view's largest move in one frame about each step that could snap it (B312): C# for the open Editor's Play mode that hooks every frame, keeps where the camera is in a frame of reference (a boat's, or the world's), and when a watched state changes records the largest move in one frame from that frame to 0.6 s after, named by the state it changed to; read() returns the lines so far.
export const install = ({ frame, state }) => `var vjRec = new System.Collections.Generic.List<string>(); System.AppDomain.CurrentDomain.SetData("viewjumps.rec", vjRec);
var vjOld = (UnityEngine.Events.UnityAction)System.AppDomain.CurrentDomain.GetData("viewjumps.hook"); if (vjOld != null) UnityEngine.Application.onBeforeRender -= vjOld;
UnityEngine.Vector3 VjAt() { var c = UnityEngine.Camera.main.transform.position; ${frame ? `var fr = ${frame}; return fr != null ? fr.InverseTransformPoint(c) : c;` : 'return c;'} }
string VjState() => ${state};
var vjLast = VjAt(); string vjWas = VjState(); float vjAt = -1f, vjMost = 0f; string vjWhat = "";
UnityEngine.Events.UnityAction vjHook = () => { if (UnityEngine.Camera.main == null) return; var c = VjAt(); float d = (c - vjLast).magnitude; vjLast = c; string now = VjState();
  if (now != vjWas) { if (vjAt >= 0f) vjRec.Add(vjWhat + "|" + vjMost.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture)); vjAt = GameClock.Time; vjMost = d; vjWhat = vjWas + " to " + now; vjWas = now; }
  else if (vjAt >= 0f && GameClock.Time - vjAt < 0.6f) vjMost = UnityEngine.Mathf.Max(vjMost, d);
  else if (vjAt >= 0f) { vjRec.Add(vjWhat + "|" + vjMost.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture)); vjAt = -1f; } };
System.AppDomain.CurrentDomain.SetData("viewjumps.hook", vjHook); UnityEngine.Application.onBeforeRender += vjHook; return 1;`;

export const read = 'var r = (System.Collections.Generic.List<string>)System.AppDomain.CurrentDomain.GetData("viewjumps.rec"); return r == null ? "" : string.Join("\\n", r);';

export const remove = 'var h = (UnityEngine.Events.UnityAction)System.AppDomain.CurrentDomain.GetData("viewjumps.hook"); if (h != null) UnityEngine.Application.onBeforeRender -= h; System.AppDomain.CurrentDomain.SetData("viewjumps.hook", null); return 1;';

export function lines(text) {
  return text.split('\n').filter(Boolean).map((l) => { const [what, m] = l.split('|'); return { what, most: Number(m) }; });
}
