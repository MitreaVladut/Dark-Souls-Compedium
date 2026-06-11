using Dark_Souls_1_Wiki.Models;
using System.Linq;

namespace Dark_Souls_1_Wiki.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            
            if (context.Locations.Any())
            {
                return;   
            }

            // Weapon Category seed
            var categories = new Category[]
            {
                new Category { Name = "Straight Swords" },
                new Category { Name = "Greatswords" },
                new Category { Name = "Ultra Greatswords" },
                new Category { Name = "Katanas" },
                new Category { Name = "Halberds" },
                new Category { Name = "Thrusting Swords" },
                new Category { Name = "Curved Swords" },
                new Category { Name = "Magic Catalysts" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges(); 


            // Location seed
            var locations = new Location[]
            {
                new Location { Name = "Undead Asylum", Description = "An isolated prison in the north where Hollows are locked away to await the end of the world.", KeyFeatures = "Asylum Demon, Snuggly the Crow, Stray Demon", ConnectedTo = "Firelink Shrine", ImageUrl = "undead_asylum.jpg" },

                new Location { Name = "Firelink Shrine", Description = "A place of brief respite, gathering point for the undead.", KeyFeatures = "Bonfire, NPCs, Crestfallen Warrior", ConnectedTo = "Undead Burg, New Londo Ruins, The Catacombs", ImageUrl = "firelink.jpg" },

                new Location { Name = "Undead Burg", Description = "An abandoned city serving as a treacherous path to the bells.", KeyFeatures = "Hollows, Black Knight, Hellkite Wyvern", ConnectedTo = "Firelink Shrine, Undead Parish, Depths", ImageUrl = "undead_burg.jpg" },

                new Location { Name = "Undead Parish", Description = "A ruined church district guarding the first Bell of Awakening.", KeyFeatures = "Bell Gargoyles, Andre the Blacksmith", ConnectedTo = "Undead Burg, Darkroot Garden, Sen's Fortress", ImageUrl = "undead_parish.jpg" },

                new Location { Name = "Depths", Description = "A dark, damp sewer system infested with basilisks and rats.", KeyFeatures = "Gaping Dragon, Large Ember, Basilisks", ConnectedTo = "Lower Undead Burg, Blighttown", ImageUrl = "depths.jpg" },

                new Location { Name = "Blighttown", Description = "A poisonous, rickety shantytown descending into a vast, toxic swamp.", KeyFeatures = "Poison swamp, Blowdart Snipers, Chaos Witch Quelaag", ConnectedTo = "Depths, Valley of Drakes, The Great Hollow", ImageUrl = "blighttown.jpg" },

                new Location { Name = "The Great Hollow", Description = "The hollowed-out inside of a massive archtree leading deep underground.", KeyFeatures = "Basilisks, Crystal Lizards, Mushroom People", ConnectedTo = "Blighttown, Ash Lake", ImageUrl = "great_hollow.jpg" },

                new Location { Name = "Ash Lake", Description = "A primordial realm untouched by the Age of Fire, supported by endless archtrees.", KeyFeatures = "Everlasting Dragon, Black Hydra, Endless Sand", ConnectedTo = "The Great Hollow", ImageUrl = "ash_lake.jpg" },

                new Location { Name = "Sen's Fortress", Description = "An ancient, trap-filled proving ground for those attempting to reach the city of the Gods.", KeyFeatures = "Pendulum axes, Mimics, Iron Golem", ConnectedTo = "Undead Parish, Anor Londo", ImageUrl = "sens_fortress.jpg" },

                new Location { Name = "Anor Londo", Description = "City of the Gods, illuminated by a false sun.", KeyFeatures = "Silver Knights, Giant Sentinels, Illusion", ConnectedTo = "Sen's Fortress, Duke's Archives, Painted World", ImageUrl = "anor_londo.jpg" },

                new Location { Name = "Painted World of Ariamis", Description = "An artificial, snowy world contained within a massive painting, serving as a prison for the unwanted.", KeyFeatures = "Phalanx, Crow Demons, Crossbreed Priscilla", ConnectedTo = "Anor Londo", ImageUrl = "painted_world.jpg" },

                new Location { Name = "Darkroot Garden", Description = "A lush, overgrown magical forest hiding ancient graves and protective hunters.", KeyFeatures = "Moonlight Butterfly, Great Grey Wolf Sif, Forest Hunters", ConnectedTo = "Undead Parish, Darkroot Basin", ImageUrl = "darkroot_garden.jpg" },

                new Location { Name = "Darkroot Basin", Description = "A deep, watery basin below the garden, home to terrifying crystalline creatures.", KeyFeatures = "Hydra, Havel the Rock, Golden Crystal Golem", ConnectedTo = "Darkroot Garden, Undead Burg, Valley of Drakes", ImageUrl = "darkroot_basin.jpg" },

                new Location { Name = "Valley of Drakes", Description = "A narrow, perilous gorge populated by vicious drakes and an undead dragon.", KeyFeatures = "Blue Drakes, Undead Dragon", ConnectedTo = "New Londo Ruins, Blighttown, Darkroot Basin", ImageUrl = "valley_of_drakes.jpg" },

                new Location { Name = "New Londo Ruins", Description = "A sunken, ghost-infested city that was flooded to contain the spread of the Abyss.", KeyFeatures = "Ghosts, Darkwraiths, The Four Kings", ConnectedTo = "Firelink Shrine, Valley of Drakes, The Abyss", ImageUrl = "new_londo_ruins.jpg" },

                new Location { Name = "The Duke's Archives", Description = "A massive library where Seath the Scaleless conducts his mad, crystalline research.", KeyFeatures = "Crystal Hollows, Channelers, Big Hat Logan", ConnectedTo = "Anor Londo, Crystal Cave", ImageUrl = "dukes_archives.jpg" },

                new Location { Name = "Crystal Cave", Description = "A treacherous cavern filled with invisible paths and primordial crystals.", KeyFeatures = "Invisible walkways, Moonlight Butterflies, Seath the Scaleless", ConnectedTo = "The Duke's Archives", ImageUrl = "crystal_cave.jpg" },

                new Location { Name = "The Catacombs", Description = "An underground graveyard patrolled by regenerating skeletons and dark necromancers.", KeyFeatures = "Necromancers, Skeleton Wheels, Pinwheel", ConnectedTo = "Firelink Shrine, Tomb of the Giants", ImageUrl = "catacombs.jpg" },

                new Location { Name = "Tomb of the Giants", Description = "A pitch-black cavern littered with the bones of ancient giants.", KeyFeatures = "Total darkness, Skeleton Beasts, Gravelord Nito", ConnectedTo = "The Catacombs", ImageUrl = "tomb_of_the_giants.jpg" },

                new Location { Name = "Demon Ruins", Description = "The fiery, ruined remnants of the ancient civilization of Izalith.", KeyFeatures = "Lava, Ceaseless Discharge, Capra Demons", ConnectedTo = "Blighttown, Lost Izalith", ImageUrl = "demon_ruins.jpg" },

                new Location { Name = "Lost Izalith", Description = "A crumbling underground city drowned in lava, the birthplace of chaos demons.", KeyFeatures = "Bounding Demons, Chaos Eaters, The Bed of Chaos", ConnectedTo = "Demon Ruins", ImageUrl = "lost_izalith.jpg" },

                new Location { Name = "Kiln of the First Flame", Description = "The ash-covered ruins at the center of the world where Lord Gwyn linked the fire.", KeyFeatures = "Black Knights, Ashes, Gwyn Lord of Cinder", ConnectedTo = "Firelink Altar", ImageUrl = "kiln_of_the_first_flame.jpg" }
            };
            context.Locations.AddRange(locations);

            // Boss seed
            var bosses = new Boss[]
            {
                // --- The Early Game ---
                new Boss { Name = "Asylum Demon", Location = "Undead Asylum", Description = "The warden of the Undead Asylum, wielding a massive greathammer to crush escaping Hollows.", ImageUrl = "asylum_demon.jpg" },
                new Boss { Name = "Taurus Demon", Location = "Undead Burg", Description = "A lesser demon from the ruins of Izalith that has wandered up to the Undead Burg.", ImageUrl = "taurus_demon.jpg" },
                new Boss { Name = "Bell Gargoyles", Location = "Undead Parish", Description = "Twin gargoyles animated to guard the first Bell of Awakening.", ImageUrl = "bell_gargoyles.jpg" },
                new Boss { Name = "Capra Demon", Location = "Lower Undead Burg", Description = "A brutal demon wielding twin machetes, accompanied by two undead attack dogs.", ImageUrl = "capra_demon.jpg" },
                new Boss { Name = "Gaping Dragon", Location = "Depths", Description = "A distant descendant of the everlasting dragons, twisted by its eternal hunger.", ImageUrl = "gaping_dragon.jpg" },

                // --- Mid Game & The Bells ---
                new Boss { Name = "Chaos Witch Quelaag", Location = "Blighttown", Description = "A daughter of the Witch of Izalith, mutated into a half-spider demon, fiercely protecting her blind sister.", ImageUrl = "quelaag.png" },
                new Boss { Name = "Iron Golem", Location = "Sen's Fortress", Description = "A massive construct powered by a bone of an everlasting dragon, guarding the path to Anor Londo.", ImageUrl = "iron_golem.png" },
                new Boss { Name = "Ornstein & Smough", Location = "Anor Londo", Description = "The ultimate test for the Chosen Undead. The dragonslayer and the executioner stand together.", ImageUrl = "ornstein_smough.png" },

                // --- The Lord Souls ---
                new Boss { Name = "Seath the Scaleless", Location = "Crystal Cave", Description = "The pale dragon who betrayed his own kind, now driven mad by his research into the Primordial Crystal.", ImageUrl = "seath.png" },
                new Boss { Name = "Gravelord Nito", Location = "Tomb of the Giants", Description = "First of the Dead. He administers the plague of death from the deepest darkness.", ImageUrl = "nito.png" },
                new Boss { Name = "The Four Kings", Location = "The Abyss", Description = "Former leaders of New Londo who fell to the temptation of dark lifedrain, swallowed by the Abyss.", ImageUrl = "four_kings.jpg" },
                new Boss { Name = "The Bed of Chaos", Location = "Lost Izalith", Description = "The source of all demons. A twisted manifestation of the Witch of Izalith's failed attempt to recreate the First Flame.", ImageUrl = "bed_of_chaos.jpg" },

                // --- Demons & Optional Encounters ---
                new Boss { Name = "Ceaseless Discharge", Location = "Demon Ruins", Description = "The youngest child of Izalith, transformed into a giant of lava, mourning his lost sisters.", ImageUrl = "ceaseless_discharge.jpg" },
                new Boss { Name = "Demon Firesage", Location = "Demon Ruins", Description = "A master of fire arts and the first demon, resembling the Asylum Demon but wreathed in flames.", ImageUrl = "demon_firesage.png" },
                new Boss { Name = "Centipede Demon", Location = "Demon Ruins", Description = "A horrific amalgamation of limbs and lava, born from the Orange Charred Ring.", ImageUrl = "centipede_demon.jpg" },
                new Boss { Name = "Great Grey Wolf Sif", Location = "Darkroot Garden", Description = "The loyal companion of Artorias the Abysswalker, fiercely guarding his master's grave and ring.", ImageUrl = "sif.jpg" },
                new Boss { Name = "Moonlight Butterfly", Location = "Darkroot Garden", Description = "A magical creation of Seath the Scaleless that feasts upon the flora of the Darkroot Garden.", ImageUrl = "moonlight_butterfly.jpg" },
                new Boss { Name = "Pinwheel", Location = "The Catacombs", Description = "A necromancer who stole the power of Gravelord Nito. He commands the Rite of Kindling.", ImageUrl = "pinwheel.jpeg" },
                new Boss { Name = "Crossbreed Priscilla", Location = "Painted World of Ariamis", Description = "A gentle crossbreed trapped in a painted world, fearing her own lifehunter abilities.", ImageUrl = "priscilla.jpg" },

                // --- The Finale ---
                new Boss { Name = "Gwyn, Lord of Cinder", Location = "Kiln of the First Flame", Description = "The former Lord of Sunlight, now a hollowed shell forever burning to sustain the fading age of fire.", ImageUrl = "gwyn.jpg" }
            };
            context.Bosses.AddRange(bosses);


            int straightSwordId = context.Categories.First(c => c.Name == "Straight Swords").Id;
            int greatswordId = context.Categories.First(c => c.Name == "Greatswords").Id;
            int ultraGSId = context.Categories.First(c => c.Name == "Ultra Greatswords").Id;
            int katanaId = context.Categories.First(c => c.Name == "Katanas").Id;
            int halberdId = context.Categories.First(c => c.Name == "Halberds").Id;
            int thrustingId = context.Categories.First(c => c.Name == "Thrusting Swords").Id;
            int curvedId = context.Categories.First(c => c.Name == "Curved Swords").Id;
            int catalystId = context.Categories.First(c => c.Name == "Magic Catalysts").Id;

            var weapons = new Weapon[]
            {
                // --- Straight Swords ---
                new Weapon { Name = "Longsword", Type = "Standard/Thrust", Damage = "80", Description = "A highly accessible straight sword. Features a versatile moveset.", CategoryId = straightSwordId, ImageUrl = "longsword.png" },
                new Weapon { Name = "Balder Side Sword", Type = "Standard/Thrust", Damage = "80", Description = "Wielded by the knights of the ruined kingdom of Balder. Excellent reach.", CategoryId = straightSwordId, ImageUrl = "balder_side_sword.png" },
                new Weapon { Name = "Sunlight Straight Sword", Type = "Standard/Thrust", Damage = "82", Description = "The sword of Solaire of Astora. A well-forged standard sword.", CategoryId = straightSwordId, ImageUrl = "sunlight_straight_sword.png" },

                // --- Greatswords ---
                new Weapon { Name = "Claymore", Type = "Standard/Thrust", Damage = "103", Description = "A larger type of greatsword. Can be wielded with two hands.", CategoryId = greatswordId, ImageUrl = "claymore.png" },
                new Weapon { Name = "Black Knight Sword", Type = "Standard", Damage = "205", Description = "Greatsword of the black knights who wander Lordran.", CategoryId = greatswordId, ImageUrl = "black_knight_sword.png" },
                new Weapon { Name = "Moonlight Greatsword", Type = "Magic", Damage = "132", Description = "Born from the soul of Seath the Scaleless. Unleashes waves of moonlight.", CategoryId = greatswordId, ImageUrl = "moonlight_greatsword.png" },

                // --- Ultra Greatswords ---
                new Weapon { Name = "Zweihander", Type = "Standard", Damage = "130", Description = "One of the heaviest swords, requiring immense strength to wield.", CategoryId = ultraGSId, ImageUrl = "zweihander.png" },
                new Weapon { Name = "Greatsword", Type = "Standard", Damage = "130", Description = "A standard ultra greatsword. Capable of cleaving enemies in twain.", CategoryId = ultraGSId, ImageUrl = "greatsword_ugs.png" },

                // --- Katanas ---
                new Weapon { Name = "Uchigatana", Type = "Slash/Thrust", Damage = "90", Description = "A fine katana forged in an eastern land, inflicts severe bleeding.", CategoryId = katanaId, ImageUrl = "uchigatana.png" },
                new Weapon { Name = "Washing Pole", Type = "Slash/Thrust", Damage = "90", Description = "An exceptionally long katana. Fragile but has incredible reach.", CategoryId = katanaId, ImageUrl = "washing_pole.png" },
                new Weapon { Name = "Iaito", Type = "Slash", Damage = "88", Description = "Katana meant for rapid drawing attacks. Highly deadly.", CategoryId = katanaId, ImageUrl = "iaito.png" },

                // --- Halberds ---
                new Weapon { Name = "Halberd", Type = "Standard/Thrust", Damage = "110", Description = "A polearm that requires careful timing but deals massive damage.", CategoryId = halberdId, ImageUrl = "halberd.png" },
                new Weapon { Name = "Black Knight Halberd", Type = "Standard", Damage = "245", Description = "Wielded by the Black Knights who faced the Chaos Demons.", CategoryId = halberdId, ImageUrl = "black_knight_halberd.png" },
                new Weapon { Name = "Gargoyle's Halberd", Type = "Standard", Damage = "115", Description = "Bronze halberd wielded by the Bell Gargoyles.", CategoryId = halberdId, ImageUrl = "gargoyles_halberd.png" },

                // --- Thrusting Swords ---
                new Weapon { Name = "Estoc", Type = "Thrust", Damage = "75", Description = "A large thrusting sword that can attack from behind a shield.", CategoryId = thrustingId, ImageUrl = "estoc.png" },
                new Weapon { Name = "Rapier", Type = "Thrust", Damage = "73", Description = "A standard thrusting sword. Deadly when used for critical hits.", CategoryId = thrustingId, ImageUrl = "rapier.png" },

                // --- Curved Swords ---
                new Weapon { Name = "Falchion", Type = "Slash", Damage = "82", Description = "Curved sword used by wanderers. Excellent for rapid slashing.", CategoryId = curvedId, ImageUrl = "falchion.png" },
                new Weapon { Name = "Quelaag's Furysword", Type = "Slash/Fire", Damage = "90", Description = "Created from the soul of Quelaag. Engulfed in chaos flames.", CategoryId = curvedId, ImageUrl = "quelaags_furysword.png" },

                // --- Magic Catalysts ---
                new Weapon { Name = "Sorcerer's Catalyst", Type = "Strike", Damage = "40", Description = "Catalyst used by sorcerers of the Vinheim Dragon School.", CategoryId = catalystId, ImageUrl = "sorcerers_catalyst.png" },
                new Weapon { Name = "Logan's Catalyst", Type = "Strike", Damage = "40", Description = "Catalyst of Big Hat Logan, used to cast profound sorceries.", CategoryId = catalystId, ImageUrl = "logans_catalyst.png" }
            };
            context.Weapons.AddRange(weapons);

            // Armors seed
            var armors = new Armor[]
            {
                new Armor { Name = "Knight Set", Type = "Medium", Weight = 25, Description = "Standard armor of a nameless knight. Crafted from solid metal.", Location = "Darkroot Basin", ImageUrl = "knight_set.png" },
                new Armor { Name = "Wanderer Set", Type = "Light", Weight = 12, Description = "Sturdy leather armor worn by a nameless wanderer.", Location = "Blighttown", ImageUrl = "wanderer_set.png" },
                new Armor { Name = "Thief Set", Type = "Light", Weight = 9, Description = "Dark cloth mask and leather armor of a stealthy rogue.", Location = "Lower Undead Burg", ImageUrl = "thief_set.png" },
                new Armor { Name = "Sorcerer Set", Type = "Light", Weight = 10, Description = "Cloak of a sorcerer studying at the Vinheim Dragon School.", Location = "Lower Undead Burg", ImageUrl = "sorcerer_set.png" },
                new Armor { Name = "Pyromancer Set", Type = "Light", Weight = 14, Description = "Tattered, fire-resistant clothing of a Great Swamp pyromancer.", Location = "Blighttown", ImageUrl = "pyromancer_set.png" },
                new Armor { Name = "Cleric Set", Type = "Medium", Weight = 22, Description = "White robe and sturdy armor of a cleric on a holy pilgrimage.", Location = "The Catacombs", ImageUrl = "cleric_set.png" },
                new Armor { Name = "Black Iron Set", Type = "Heavy", Weight = 40, Description = "Armor of Black Iron Tarkus. Offers immense physical defense.", Location = "Anor Londo", ImageUrl = "black_iron_set.png" },
                new Armor { Name = "Smough's Set", Type = "Heavy", Weight = 45, Description = "Grotesque, massive armor worn by Executioner Smough.", Location = "Firelink Shrine", ImageUrl = "smoughs_set.png" },
                new Armor { Name = "Ornstein's Set", Type = "Medium", Weight = 29, Description = "Golden lion armor imbued with the power of lightning.", Location = "Firelink Shrine", ImageUrl = "ornsteins_set.png" },
                new Armor { Name = "Artorias' Set", Type = "Medium", Weight = 23, Description = "Armor of Artorias the Abysswalker, scarred and tainted by the Abyss.", Location = "Firelink Shrine", ImageUrl = "artorias_set.png" },
                new Armor { Name = "Crimson Set", Type = "Light", Weight = 14, Description = "Bright crimson robes worn by the sealers of New Londo.", Location = "Blighttown", ImageUrl = "crimson_set.png" },
                new Armor { Name = "Gold-Hemmed Black Set", Type = "Light", Weight = 16, Description = "Dark robes belonging to the Witch of Izalith and her daughters.", Location = "Demon Ruins", ImageUrl = "gold_hemmed_set.png" },
                new Armor { Name = "Catarina Set", Type = "Heavy", Weight = 34, Description = "Distinctively shaped armor worn by the proud Knights of Catarina.", Location = "Sen's Fortress", ImageUrl = "catarina_set.png" },
                new Armor { Name = "Brass Set", Type = "Medium", Weight = 24, Description = "Brass armor of the Darkmoon Knightess, hiding a hideous form.", Location = "Anor Londo", ImageUrl = "brass_set.png" },
                new Armor { Name = "Dark Set", Type = "Medium", Weight = 26, Description = "Armor of the Darkwraiths, reminiscent of a skeletal form.", Location = "Firelink Altar", ImageUrl = "dark_set.png" },
                new Armor { Name = "Silver Knight Set", Type = "Medium", Weight = 26, Description = "Armor of the Silver Knights who remained to protect Anor Londo.", Location = "Anor Londo", ImageUrl = "silver_knight_set.png" },
                new Armor { Name = "Black Knight Set", Type = "Heavy", Weight = 31, Description = "Burned black armor of the knights who followed Gwyn into the flame.", Location = "Kiln of the First Flame", ImageUrl = "black_knight_set.png" },
                new Armor { Name = "Giant Armor Set", Type = "Heavy", Weight = 41, Description = "Brass armor worn by the towering Giant Sentinels of Anor Londo.", Location = "Anor Londo", ImageUrl = "giant_armor_set.png" },
                new Armor { Name = "Xanthous Set", Type = "Light", Weight = 15, Description = "Yellow cloth set featuring an oversized, bizarrely shaped crown.", Location = "Painted World of Ariamis", ImageUrl = "xanthous_set.png" },
                new Armor { Name = "Paladin Set", Type = "Medium", Weight = 27, Description = "Blessed armor of Paladin Leeroy, heavily resistant to curses.", Location = "Tomb of the Giants", ImageUrl = "paladin_set.png" }
            };
            context.Armors.AddRange(armors);
            context.SaveChanges();

            var reviews = new Review[]
                {
                    new Review {
                        AuthorNickname = "Solaire of Astora",
                        Content = "This is quite the boss for early game, the jump attack is a neat thing to add, in order to help early, unexperienced players.",
                        CreatedAt = DateTime.Now.AddDays(-2),
                        BossId = context.Bosses.FirstOrDefault(b => b.Name == "Taurus Demon")?.Id
                    },
                    new Review {
                        AuthorNickname = "Siegmeyer of Catarina",
                        Content = "Mmm... mmm... I'm in quite a pickle. These swinging axes are proving to be quite troublesome.",
                        CreatedAt = DateTime.Now.AddDays(-5),
                        LocationId = context.Locations.FirstOrDefault(l => l.Name == "Sen's Fortress")?.Id
                    },
                    new Review {
                        AuthorNickname = "Solaire of Astora",
                        Content = "If only I could be so grossly incandescent! A magnificent blade indeed.",
                        CreatedAt = DateTime.Now.AddDays(-10),
                        WeaponId = context.Weapons.FirstOrDefault(w => w.Name == "Sunlight Straight Sword")?.Id
                    },
                    new Review {
                        AuthorNickname = "Gwyn Lord of Cinder",
                        Content = "The flame must be linked. The dark must not prevail.",
                        CreatedAt = DateTime.Now.AddMonths(-1),
                        LocationId = context.Locations.FirstOrDefault(l => l.Name == "Kiln of the First Flame")?.Id
                    },
                    new Review {
                        AuthorNickname = "Siegmeyer of Catarina",
                        Content = "This armor is remarkably sturdy! Though some may say it resembles an onion, it has saved my life countless times.",
                        CreatedAt = DateTime.Now.AddDays(-3),
                        ArmorId = context.Armors.FirstOrDefault(a => a.Name == "Catarina Set")?.Id
                    }
                };
            context.Reviews.AddRange(reviews);
            context.SaveChanges();
        }
    }
}   