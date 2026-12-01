using UnityEngine;

namespace GravityBreak
{
    public static class PrototypeLevel
    {
        static readonly Color Structure = new Color(.18f, .27f, .36f);
        static readonly Color Amber = new Color(1, .72f, .2f);
        public static GameObject Shape(string name, Vector2 position, Vector2 size, Color color, Transform parent = null)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            go.transform.localScale = size;
            if (parent) go.transform.SetParent(parent, true);
            go.AddComponent<SpriteRenderer>().color = color;
            go.AddComponent<PrototypeShape>();
            return go;
        }
        static GameObject Solid(string name, Vector2 position, Vector2 size, Transform parent)
        {
            var go = Shape(name, position, size, Structure, parent);
            go.AddComponent<BoxCollider2D>();
            return go;
        }
        static void Label(string words, Vector2 position, Transform parent, float size = .28f)
        {
            var go = new GameObject(words);
            go.transform.SetParent(parent);
            go.transform.position = position;
            var label = go.AddComponent<TextMesh>();
            label.text = words;
            label.fontSize = 48;
            label.characterSize = size;
            label.anchor = TextAnchor.MiddleCenter;
            label.color = new Color(.55f, .7f, .8f);
            go.GetComponent<MeshRenderer>().sortingOrder = -1;
        }
        static void Hazard(string name, Vector2 position, Vector2 size, Transform parent)
        {
            var go = Shape(name, position, size, new Color(1, .2f, .26f), parent);
            go.AddComponent<BoxCollider2D>().isTrigger = true;
            go.AddComponent<FactoryHazard>();
        }
        static void Robot(Vector2 position, Transform parent)
        {
            var go = Shape("Security robot (3 hits)", position, new Vector2(1, 1.2f), new Color(1, .35f, .28f), parent);
            go.AddComponent<BoxCollider2D>();
            go.AddComponent<SecurityRobot>();
            Shape("Robot visor", position + new Vector2(0, .2f), new Vector2(.72f, .16f), Color.white, go.transform);
        }
        static void Relay(Vector2 position, float doorX, Transform parent)
        {
            var door = Solid("Power gate", new Vector2(doorX, 6), new Vector2(.5f, 11), parent);
            door.GetComponent<SpriteRenderer>().color = Amber;
            var go = Shape("Shoot to restore power", position, Vector2.one * .9f, Amber, parent);
            go.AddComponent<BoxCollider2D>();
            go.AddComponent<PowerSwitch>().door = door;
            Label("SHOOT", position + Vector2.up * .9f, parent, .18f);
        }
        public static void Build(GravityGame game)
        {
            var root = game.transform;
            for (int i = 0; i < 3; i++)
            {
                var room = new GameObject($"Room {i + 1}").transform;
                room.SetParent(root);
                float offset = i * 28;
                var backdrop = Shape("Factory wall", new Vector2(offset + 14, 6), new Vector2(28, 12),
                    i % 2 == 0 ? new Color(.055f, .085f, .12f) : new Color(.07f, .1f, .14f), room);
                backdrop.GetComponent<SpriteRenderer>().sortingOrder = -10;
                for (int j = 0; j < 7; j++)
                {
                    var beam = Shape("Wall panel", new Vector2(offset + j * 4 + 2, 6), new Vector2(.055f, 11), new Color(.12f, .17f, .22f), room);
                    beam.GetComponent<SpriteRenderer>().sortingOrder = -9;
                }
                Solid("Ceiling", new Vector2(offset + 14, 12), new Vector2(28, 1), room);
                if (i == 0)
                {
                    Solid("Start floor", new Vector2(5, 0), new Vector2(10, 1), room);
                    Solid("Far floor", new Vector2(22, 0), new Vector2(12, 1), room);
                    Hazard("Gap hazard", new Vector2(13, -.5f), new Vector2(6, 1), room);
                    Solid("Switch cover", new Vector2(22, 3), new Vector2(1, 5), room);
                    Relay(new Vector2(24, 9), 27.5f, room);
                    Label("01 / GRAVITY LAB", new Vector2(14, 7), room, .38f);
                    Label("E / Q: FLIP FROM A SURFACE", new Vector2(6, 4), room, .19f);
                    Label("CROSS ABOVE THE GAP", new Vector2(13, 2), room, .18f);
                }
                else if (i == 1)
                {
                    Solid("Floor", new Vector2(42, 0), new Vector2(28, 1), room);
                    Solid("Low cover", new Vector2(39, 1.5f), new Vector2(2, 2), room);
                    Solid("Raised platform", new Vector2(46, 4), new Vector2(5, .5f), room);
                    Robot(new Vector2(35, 1.1f), room);
                    Robot(new Vector2(48, 10.9f), room);
                    Relay(new Vector2(53, 2), 55.5f, room);
                    Label("02 / SECURITY BAY", new Vector2(42, 7), room, .38f);
                    Label("ROBOTS FLASH BEFORE FIRING", new Vector2(42, 6), room, .18f);
                }
                else
                {
                    Solid("Entry floor", new Vector2(59, 0), new Vector2(6, 1), room);
                    Solid("Extraction floor", new Vector2(76.5f, 0), new Vector2(15, 1), room);
                    Hazard("Reactor gap", new Vector2(65.5f, -.5f), new Vector2(7, 1), room);
                    Hazard("Ceiling electrical hazard", new Vector2(74, 11.35f), new Vector2(4, .3f), room);
                    Robot(new Vector2(60, 10.9f), room);
                    Robot(new Vector2(74, 1.1f), room);
                    Solid("Relay cover", new Vector2(76, 2), new Vector2(1, 3), room);
                    Relay(new Vector2(78, 7), 79.5f, room);
                    var lift = Shape("Extraction lift", new Vector2(82, 2), new Vector2(2.5f, 3), new Color(.15f, .65f, .4f), room);
                    lift.AddComponent<BoxCollider2D>().isTrigger = true;
                    lift.AddComponent<FactoryHazard>().extraction = true;
                    Label("LIFT", new Vector2(82, 4), room, .22f);
                    Label("03 / EXTRACTION", new Vector2(68, 7), room, .38f);
                    Label("LAND, THEN FLIP BACK BEFORE THE RED CEILING", new Vector2(67, 5.8f), room, .16f);
                }
            }
            Solid("Left boundary", new Vector2(-.5f, 6), new Vector2(1, 13), root);
            Solid("Right boundary", new Vector2(84.5f, 6), new Vector2(1, 13), root);
            var soldier = Shape("Soldier", new Vector2(3, 1.3f), new Vector2(.8f, 1.3f), new Color(.2f, .85f, 1), root);
            soldier.GetComponent<SpriteRenderer>().sortingOrder = 2;
            soldier.AddComponent<BoxCollider2D>();
            soldier.AddComponent<Rigidbody2D>();
            game.player = soldier.AddComponent<GravityPlayer>();
            game.player.blaster = Shape("Blaster", new Vector2(3.5f, 1.3f), new Vector2(.65f, .18f), Color.white, soldier.transform).transform;
            game.player.blaster.GetComponent<SpriteRenderer>().sortingOrder = 3;
        }
    }
}
