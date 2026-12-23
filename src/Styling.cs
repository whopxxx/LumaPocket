using System;

namespace Luma
{
    // Keep these choices separate from the manual wardrobe and saved look format.
    internal static class Styling
    {
        struct Palette
        {
            public readonly int Hair, Clothes, Face;
            public Palette(int hair,int clothes,int face=-1)
            {
                Hair=hair;Clothes=clothes;Face=face;
            }
        }

        // The eye colour, jewellery and prop belong to each anime character.
        // Pair colours around those fixed accents. The first half of each row
        // suits rounder eyes, the second half sharper and more mature features.
        static readonly Palette[,] Portraits={
            // Cat bell: blue eyes, gold fish charm and ruby neck bow.
            {new Palette(0,8,0),new Palette(11,0,1),new Palette(5,4,0),new Palette(8,6,2),
             new Palette(7,10,4),new Palette(2,2,4),new Palette(6,8,5),new Palette(8,4,3)},
            // Marshmallow: cream lace and pastel ribbons.
            {new Palette(6,6,1),new Palette(0,9,0),new Palette(1,0,2),new Palette(11,5,1),
             new Palette(3,6,4),new Palette(8,8,3),new Palette(1,10,4),new Palette(11,4,3)},
            // Strawberry soda: keep the berry, cherry clips and skirt in harmony.
            {new Palette(1,6,2),new Palette(11,2,1),new Palette(3,0,0),new Palette(6,0,2),
             new Palette(2,3,3),new Palette(0,10,4),new Palette(8,2,4),new Palette(3,3,5)},
            // Snow fan: cool highlights on a dark base or porcelain hair.
            {new Palette(8,7,1),new Palette(7,8,2),new Palette(5,7,0),new Palette(11,8,1),
             new Palette(2,7,3),new Palette(10,8,4),new Palette(8,10,3),new Palette(3,4,5)},
            // Archer: leaf greens, jade and amber.
            {new Palette(6,5,0),new Palette(1,11,2),new Palette(11,5,1),new Palette(3,5,2),
             new Palette(5,10,5),new Palette(9,5,4),new Palette(8,5,3),new Palette(6,10,5)},
            // Rose tea: ruby roses against warm brown, ash and near-black.
            {new Palette(1,0,2),new Palette(6,2,1),new Palette(0,8,2),new Palette(11,3,0),
             new Palette(3,2,4),new Palette(8,3,3),new Palette(0,10,4),new Palette(1,10,4)},
            // Blossom sword: blush trim and lacquered scabbard.
            {new Palette(0,8,0),new Palette(3,6,2),new Palette(11,2,1),new Palette(8,0,2),
             new Palette(2,3,5),new Palette(0,10,3),new Palette(3,2,4),new Palette(8,10,5)},
            // Stargazer: deep night colours with warm moonlight.
            {new Palette(6,4,0),new Palette(8,9,1),new Palette(7,4,2),new Palette(11,8,0),
             new Palette(4,10,4),new Palette(8,4,3),new Palette(2,9,3),new Palette(11,10,5)},
            // Laurel crown: cool gems and polished gold.
            {new Palette(11,7,1),new Palette(8,5,2),new Palette(6,8,0),new Palette(5,8,2),
             new Palette(3,7,4),new Palette(2,5,3),new Palette(8,10,4),new Palette(11,4,3)},
            // Marigold: sunlit hair and garden fabrics.
            {new Palette(1,11,0),new Palette(6,5,2),new Palette(9,11,1),new Palette(11,1,0),
             new Palette(3,5,4),new Palette(9,8,5),new Palette(1,5,3),new Palette(6,8,4)},
            // Lyrist: pearl, lilac and plum around the gold strings.
            {new Palette(8,9,1),new Palette(0,4,2),new Palette(11,9,0),new Palette(7,4,2),
             new Palette(4,10,4),new Palette(2,0,4),new Palette(8,4,3),new Palette(3,9,3)},
            // Captain: navy and white with red or gold accents.
            {new Palette(6,7,0),new Palette(11,8,1),new Palette(7,8,2),new Palette(1,7,2),
             new Palette(8,10,3),new Palette(3,8,5),new Palette(2,3,4),new Palette(6,10,5)}
        };

        enum Theme { Petal, Sundae, Honey, Meadow, Sea, Lilac, Lacquer, Midnight, Crystal, Orchid }
        static readonly Palette[,] Colours={
            {new Palette(1,6),new Palette(6,0),new Palette(11,2),new Palette(3,0)}, // Petal
            {new Palette(0,8),new Palette(8,6),new Palette(11,6),new Palette(7,6)}, // Sundae
            {new Palette(3,1),new Palette(1,1),new Palette(6,2),new Palette(11,1)}, // Honey
            {new Palette(6,5),new Palette(1,11),new Palette(3,5),new Palette(11,5)}, // Meadow
            {new Palette(6,7),new Palette(5,8),new Palette(11,7),new Palette(7,4)}, // Sea
            {new Palette(0,9),new Palette(8,9),new Palette(7,8),new Palette(11,4)}, // Lilac
            {new Palette(2,2),new Palette(3,3),new Palette(8,2),new Palette(1,10)}, // Lacquer
            {new Palette(6,10),new Palette(8,4),new Palette(4,10),new Palette(11,10)}, // Midnight
            {new Palette(2,7),new Palette(8,10),new Palette(5,10),new Palette(3,8)}, // Crystal
            {new Palette(0,10),new Palette(10,6),new Palette(3,9),new Palette(8,0)} // Orchid
        };
        struct Look
        {
            public readonly int Haircut,Garment,Accessory,Face;
            public readonly Theme Theme;
            public Look(int hair,int garment,int hat,int face,Theme theme)
            {
                Haircut=hair;Garment=garment;Accessory=hat;Face=face;Theme=theme;
            }
        }
        // Preserve the signature style of each chibi. Hats are fitted to
        // silhouettes: e.g. the witch's brim stays clear of the double buns.
        static readonly Look[,] Wardrobe={
            {new Look(0,0,1,0,Theme.Petal),new Look(6,0,9,6,Theme.Sundae),new Look(0,6,1,3,Theme.Sundae),
             new Look(2,0,1,2,Theme.Lacquer),new Look(7,0,9,7,Theme.Sea),new Look(0,0,0,4,Theme.Orchid)},
            {new Look(1,1,2,1,Theme.Honey),new Look(6,1,2,3,Theme.Meadow),new Look(1,6,2,0,Theme.Petal),
             new Look(5,1,2,2,Theme.Lacquer),new Look(1,0,2,4,Theme.Midnight),new Look(7,1,2,7,Theme.Crystal)},
            {new Look(6,2,3,0,Theme.Petal),new Look(1,2,10,6,Theme.Sundae),new Look(3,2,3,3,Theme.Honey),
             new Look(2,2,3,2,Theme.Lacquer),new Look(5,2,3,4,Theme.Orchid),new Look(7,2,0,7,Theme.Crystal)},
            {new Look(3,3,4,3,Theme.Honey),new Look(3,3,1,0,Theme.Petal),new Look(6,3,4,6,Theme.Sundae),
             new Look(3,3,3,2,Theme.Lacquer),new Look(2,3,4,4,Theme.Orchid),new Look(3,3,0,7,Theme.Midnight)},
            {new Look(4,4,5,0,Theme.Lilac),new Look(1,4,5,1,Theme.Honey),new Look(6,4,9,6,Theme.Sea),
             new Look(2,4,5,4,Theme.Midnight),new Look(5,4,5,2,Theme.Orchid),new Look(4,4,9,7,Theme.Crystal)},
            {new Look(1,5,6,5,Theme.Honey),new Look(6,5,6,0,Theme.Petal),new Look(0,5,6,6,Theme.Sundae),
             new Look(2,5,6,4,Theme.Midnight),new Look(5,5,6,2,Theme.Orchid),new Look(7,5,6,7,Theme.Crystal)},
            {new Look(6,6,7,6,Theme.Sundae),new Look(4,6,7,0,Theme.Petal),new Look(1,6,7,3,Theme.Meadow),
             new Look(2,6,7,4,Theme.Midnight),new Look(5,6,7,2,Theme.Orchid),new Look(6,6,10,2,Theme.Lacquer)},
            {new Look(1,7,8,6,Theme.Sea),new Look(0,7,8,0,Theme.Lilac),new Look(7,5,8,5,Theme.Sundae),
             new Look(7,7,8,7,Theme.Crystal),new Look(2,7,8,4,Theme.Midnight),new Look(5,7,8,2,Theme.Orchid)},
            {new Look(8,8,11,8,Theme.Sea),new Look(8,5,11,3,Theme.Sundae),new Look(8,0,9,8,Theme.Petal),
             new Look(2,8,11,6,Theme.Crystal),new Look(0,8,11,0,Theme.Lilac),new Look(8,4,10,4,Theme.Midnight)},
            {new Look(9,9,12,9,Theme.Meadow),new Look(9,2,12,6,Theme.Petal),new Look(5,9,12,2,Theme.Lacquer),
             new Look(9,4,3,9,Theme.Orchid),new Look(9,9,10,0,Theme.Sundae),new Look(4,9,12,4,Theme.Crystal)}
        };

        static Palette Pick(Palette[,] rows,int row,int hair,int clothes,Random dice)
        {
            // Omit the current colour pair without a retry loop.
            int n=rows.GetLength(1);
            for(int i=0;i<n;i++){
                Palette p=rows[row,i];
                if(p.Hair!=hair||p.Clothes!=clothes)continue;
                return rows[row,(i+1+dice.Next(n-1))%n];
            }
            return rows[row,dice.Next(n)];
        }
        public static void Shuffle(BuddyLook look,Random dice)
        {
            if(look.Portrait>=0 && look.Portrait<Portraits.GetLength(0)){
                Palette p=Pick(Portraits,look.Portrait,look.Hair,look.Clothes,dice);
                look.Hair=p.Hair;look.Clothes=p.Clothes;look.Face=p.Face;
                return;
            }
            if(look.Girl<0||look.Girl>=Wardrobe.GetLength(0))return;
            int[] prev=look.Outfit;
            int n=Wardrobe.GetLength(1),current=-1;
            for(int i=0;i<n;i++){
                Look v=Wardrobe[look.Girl,i];
                if(v.Haircut==prev[0]&&v.Garment==prev[1]&&v.Accessory==prev[2]){current=i;break;}
            }
            int choice=current<0?dice.Next(n):(current+1+dice.Next(n-1))%n;
            Look outfit=Wardrobe[look.Girl,choice];
            Palette c=Pick(Colours,(int)outfit.Theme,prev[3],prev[4],dice);
            look.Outfit=new[]{outfit.Haircut,outfit.Garment,outfit.Accessory,c.Hair,c.Clothes};
            look.Face=outfit.Face;
        }
    }
}
