# Scripts/Compat

Compile-only Papyrus stubs for soft dependencies. `tools/compile-papyrus.sh` adds this folder to
the import path (`COMPAT_DIR`) so our scripts can call these APIs. The stubs are never compiled
into PEX files and never packaged: at runtime the real scripts come from the other mod, and our
scripts check that the mod is installed before calling into it.

- `DCursesLib.psc`: the signature of Devious Curses' `DCursesLib.NumDevicesVisible`. Devious
  Curses is a soft dependency (see `BUILDING.md` and `docs/spec/README.md`).
- `RelationshipMarriageSpouseHouseScript.psc`: the signature of vanilla's `MoveSpouse` on the post-wedding quest
  `RelationshipMarriageFIN`. The pinned PAPYRUS sources do not include it; its real source is in the Creation Kit's
  `Data/Scripts.zip`. Nicole's wedding house topics call it exactly as vanilla's and HearthFires' fragments do.

Add a stub here only for a soft dependency that is not in the pinned sources under `tools/deps`.
Declare just the members we call, with signatures that match the real script exactly.
