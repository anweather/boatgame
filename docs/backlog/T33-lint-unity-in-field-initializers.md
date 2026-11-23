# T33. Lint: nothing that touches Unity in a field initializer

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by B209**

## Goal

A MonoBehaviour field initialized with something that touches Unity (`new MaterialPropertyBlock()`, `Shader.Find`,
`new Material(...)`) quietly leaves every other field of the component empty. tools/lint.mjs flags such an
initializer in a MonoBehaviour or ScriptableObject as an error on new and changed lines (a warning on old ones).

## Done when

- The lint test with a case that fails and one that passes; the lint run on the tree.
