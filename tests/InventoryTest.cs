using tinycube;

// Inventory: counts only in survival, never below 0
public static class InventoryTest {
	public static void Run() {
		Settings.Gamemode = true;
		Player.CountBlock(Block.Cobblestone, 1);
		if (Player.Inventory[Block.Cobblestone] != 0) throw new Exception("creative should not count blocks");
		Settings.Gamemode = false;
		Player.CountBlock(Block.Cobblestone, 1);
		if (Player.Inventory[Block.Cobblestone] != 1) throw new Exception("broken block was not counted");
		Player.CountBlock(Block.Cobblestone, -1);
		Player.CountBlock(Block.Cobblestone, -1);
		if (Player.Inventory[Block.Cobblestone] != 0) throw new Exception("inventory went below 0");
		Console.WriteLine("OK inventory");
	}
}
