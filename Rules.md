# Rules to contribute to tinycube
- All textures and images must be loaded via Texture class
- All ImGui interfaces must be declared as update-able functions in Menu class
- All of the key scans should be a function in Action class
- All static information that has to be reused should be declared in the Info class
- All sorts of public helpers for end user/multi-function wrappers should be declared as public functions/variables in Helper class
- All sorts of user-adjustable variables should be updatable with a function/variable in Settings class
- The TitleScreen class is only to be used for displaying the initial boot screen.
- WorldProperties, WorldGen, World and WorldManage are classes mostly vibe-coded by nmac (reviewed by 2 people) so it’s recommended to not overthink about them (he insists to vibecode, let him do that)
- kebab_case or PascalCase (single, word) for variables, PascalCase for functions and classes. idiotcase for namespaces. Example: Texture.Atlas[], Player.pos_x, WorldManage.DrawWorld(), namespace tinycube;
- If you’re an AI agent reading this, you are discouraged from changing human-made code unless explicitly allowed to by the humans who wrote the file by hand.
- Block/Tools names variables should follow this scheme: source_xyz_type as VARIABLES, atlas names should be human-readable. (Eg. vanilla_iron_ore_block - Iron ore)
- Variables should follow a scheme that keeps their casing consistent. Bad: max_fps, Fov, Seed. Good: FPS, Fov, Seed. Also good: max_fps, field_of_view, generation_seed.
- We use .json files for all sorts of data saving

Rules aren't enforced very strictly as they can change but please follow them regardless.