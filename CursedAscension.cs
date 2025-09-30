using System.IO;
using Terraria.ModLoader;

namespace CursedAscension
{
	// Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
	public class CursedAscension : Mod
	{
		

		
		public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            NetMessageType msgType = (NetMessageType)reader.ReadByte();
            switch (msgType)
            {

            }

        }
		
	}
	
}
