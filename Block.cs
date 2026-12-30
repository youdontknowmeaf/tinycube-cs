namespace tinycube;

// All blocks in the game. To add one: add its id, a line in All and (if needed) its texture in Texture.cs.
public static class Block {
	// The id is the position in All
	public const byte Grass = 0, Cobblestone = 1, Planks = 2, Bricks = 3, Snow = 4;
	// The rest of what Java 0.0.14a had
	public const byte Stone = 5, Dirt = 6, Sapling = 7, Bedrock = 8, Water = 9, Lava = 10, Sand = 11,
		Gravel = 12, gold_ore = 13, iron_ore = 14, coal_ore = 15, Log = 16, Leaves = 17;

	// Side and Bottom use the Top texture if they are not given
	public record Kind(string Name, string Top, string? Side = null, string? Bottom = null) {
		public bool Solid = true;   // can't walk through it
		public bool Opaque = true;  // hides faces of blocks next to it
		public bool Fluid = false;  // you swim in it and can't aim at it
		public bool Falls = false;  // like sand
		public bool Cross = false;  // 2 crossed pictures instead of a cube
	}

	public static readonly Kind[] All = {
		new("Grass", "grass", "grass_side", "dirt"),
		new("Cobblestone", "cobblestone"),
		new("Planks", "planks"),
		new("Bricks", "bricks"),
		new("Snow", "snow"),
		new("Stone", "stone"),
		new("Dirt", "dirt"),
		new("Sapling", "sapling") { Solid = false, Opaque = false, Cross = true },
		new("Bedrock", "bedrock"),
		new("Water", "water") { Solid = false, Opaque = false, Fluid = true },
		new("Lava", "lava") { Solid = false, Fluid = true },
		new("Sand", "sand") { Falls = true },
		new("Gravel", "gravel") { Falls = true },
		new("Gold ore", "gold_ore"),
		new("Iron ore", "iron_ore"),
		new("Coal ore", "coal_ore"),
		new("Log", "log_top", "log", "log_top"),
		new("Leaves", "leaves") { Opaque = false },
		/* Syntax example
		new("TNT lit",	"tnt_lit_up",	"tnt_lit_side",		"tnt_lit_botom") {	Fluid = true,	Falls = true,	Solid = false },
			name		texture (up)	texture (sides)		texture (bottom)	public record Kind[] explains these
			Mandatory	Mandatory		Optional			Optional			Optional
																				I choose these to behave kinda like minecraft's lit TNT
		 */
	};
}
