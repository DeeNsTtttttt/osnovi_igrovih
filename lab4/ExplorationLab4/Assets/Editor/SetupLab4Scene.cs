using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SetupLab4Scene
{
    private const string ScenePath = "Assets/Scenes/Lab4_Exploration.unity";

    [MenuItem("Lab4/Build Exploration Demo Scene")]
    public static void BuildSceneFromTopMenu()
    {
        BuildScene();
    }

    [MenuItem("Tools/Lab4/Build Exploration Demo Scene")]
    public static void BuildSceneFromToolsMenu()
    {
        BuildScene();
    }

    public static void BuildScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "Lab4_Exploration";

        Material floor = CreateMaterial("Floor_Mat", new Color(0.22f, 0.23f, 0.24f));
        Material wall = CreateMaterial("Wall_Mat", new Color(0.42f, 0.43f, 0.46f));
        Material note = CreateMaterial("Note_Mat", new Color(0.82f, 0.68f, 0.35f));
        Material npc = CreateMaterial("NPC_Mat", new Color(0.25f, 0.45f, 0.85f));
        Material door = CreateMaterial("ExitDoor_Mat", new Color(0.35f, 0.16f, 0.08f));
        Material pedestal = CreateMaterial("Pedestal_Mat", new Color(0.28f, 0.21f, 0.16f));

        CreateEnvironment(floor, wall, door, out GameObject exitDoor);
        CreateLights();
        CreatePlayer();
        CreateSystems(exitDoor);
        CreateNotes(note, pedestal);
        CreateNpc(npc);

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorUtility.DisplayDialog("Lab4", "Exploration demo scene created at " + ScenePath, "OK");
    }

    private static Material CreateMaterial(string name, Color color)
    {
        Directory.CreateDirectory("Assets/Generated");
        string path = "Assets/Generated/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }

        material.color = color;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void CreateEnvironment(Material floorMaterial, Material wallMaterial, Material doorMaterial, out GameObject exitDoor)
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Archive_Floor";
        floor.transform.localScale = new Vector3(3.2f, 1f, 3.2f);
        floor.GetComponent<Renderer>().sharedMaterial = floorMaterial;

        CreateBox("Back_Wall", new Vector3(0f, 1.7f, 16f), new Vector3(32f, 3.4f, 0.8f), wallMaterial);
        CreateBox("Front_Wall_Left", new Vector3(-9f, 1.7f, -16f), new Vector3(14f, 3.4f, 0.8f), wallMaterial);
        CreateBox("Front_Wall_Right", new Vector3(9f, 1.7f, -16f), new Vector3(14f, 3.4f, 0.8f), wallMaterial);
        CreateBox("Left_Wall", new Vector3(-16f, 1.7f, 0f), new Vector3(0.8f, 3.4f, 32f), wallMaterial);
        CreateBox("Right_Wall", new Vector3(16f, 1.7f, 0f), new Vector3(0.8f, 3.4f, 32f), wallMaterial);

        CreateBox("Archive_Shelf_01", new Vector3(-7f, 1.2f, 2.5f), new Vector3(1.2f, 2.4f, 8f), wallMaterial);
        CreateBox("Archive_Shelf_02", new Vector3(7f, 1.2f, 4f), new Vector3(1.2f, 2.4f, 8f), wallMaterial);
        CreateBox("Broken_Pillar", new Vector3(0f, 1.1f, 7.5f), new Vector3(1.5f, 2.2f, 1.5f), wallMaterial);
        CreateBox("Side_Room_Block", new Vector3(-9f, 1.4f, -5f), new Vector3(5f, 2.8f, 0.8f), wallMaterial);
        CreateBox("Quest_Altar", new Vector3(0f, 0.6f, 12f), new Vector3(3f, 1.2f, 1.5f), wallMaterial);

        exitDoor = CreateBox("ExitDoor_ClosedUntilQuest", new Vector3(0f, 1.6f, -16f), new Vector3(3.2f, 3.2f, 0.6f), doorMaterial);
    }

    private static GameObject CreateBox(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.position = position;
        box.transform.localScale = scale;
        box.GetComponent<Renderer>().sharedMaterial = material;
        return box;
    }

    private static void CreateLights()
    {
        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.05f;
        lightObject.transform.rotation = Quaternion.Euler(48f, -28f, 0f);

        CreatePointLight("Warm_Note_Light", new Vector3(-8f, 3f, 9f), new Color(1f, 0.72f, 0.42f), 3.5f, 9f);
        CreatePointLight("Cold_NPC_Light", new Vector3(9f, 3f, -4f), new Color(0.45f, 0.65f, 1f), 2.6f, 8f);
    }

    private static void CreatePointLight(string name, Vector3 position, Color color, float intensity, float range)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = position;
        Light light = obj.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
    }

    private static GameObject CreatePlayer()
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1f, -12f);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());

        CharacterController characterController = player.AddComponent<CharacterController>();
        characterController.height = 2f;
        characterController.radius = 0.5f;

        GameObject cameraObject = new GameObject("PlayerCamera");
        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition = new Vector3(0f, 0.75f, 0f);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 68f;
        cameraObject.AddComponent<AudioListener>();
        cameraObject.tag = "MainCamera";

        ExplorerController controller = player.AddComponent<ExplorerController>();
        SetObject(controller, "playerCamera", cameraObject.transform);
        return player;
    }

    private static void CreateSystems(GameObject exitDoor)
    {
        GameObject systems = new GameObject("NarrativeSystems");
        systems.AddComponent<NarrativeUI>();
        systems.AddComponent<Inventory>();
        QuestManager quest = systems.AddComponent<QuestManager>();
        SetInt(quest, "totalNotes", 3);
        SetBool(quest, "requireNpcDialogue", true);
        SetObject(quest, "exitDoor", exitDoor);
    }

    private static void CreateNotes(Material noteMaterial, Material pedestalMaterial)
    {
        CreateNote(
            "Note_01_Entry",
            new Vector3(-8f, 0.9f, 9f),
            "Записка смотрителя",
            "Архив снова открыт. Я оставил три записи в разных частях зала, чтобы новый смотритель понял, что здесь произошло. Без них дверь не откроется.",
            noteMaterial,
            pedestalMaterial
        );

        CreateNote(
            "Note_02_Shelves",
            new Vector3(6.5f, 0.9f, 8.5f),
            "Фрагмент хроники",
            "Дверь закрыли после пропажи старого смотрителя. Он считал, что выход должен открываться только тем, кто внимательно осмотрел архив и поговорил с Хранителем.",
            noteMaterial,
            pedestalMaterial
        );

        CreateNote(
            "Note_03_Altar",
            new Vector3(0f, 1.5f, 12f),
            "Последняя страница",
            "Похоже, обычного ключа нет. Нужно собрать все записи и спросить Хранителя о двери. После этого механизм должен разблокироваться.",
            noteMaterial,
            pedestalMaterial
        );
    }

    private static void CreateNote(string name, Vector3 position, string title, string content, Material noteMaterial, Material pedestalMaterial)
    {
        GameObject pedestal = CreateBox(name + "_Pedestal", position + Vector3.down * 0.45f, new Vector3(1.1f, 0.45f, 1.1f), pedestalMaterial);
        GameObject note = GameObject.CreatePrimitive(PrimitiveType.Cube);
        note.name = name;
        note.transform.position = position;
        note.transform.localScale = new Vector3(0.75f, 0.08f, 0.48f);
        note.transform.rotation = Quaternion.Euler(0f, 25f, 0f);
        note.GetComponent<Renderer>().sharedMaterial = noteMaterial;

        BoxCollider collider = note.GetComponent<BoxCollider>();
        collider.isTrigger = true;
        collider.size = new Vector3(2.8f, 6f, 2.8f);

        Note script = note.AddComponent<Note>();
        note.AddComponent<InteractableHighlight>();
        SetString(script, "noteTitle", title);
        SetString(script, "noteContent", content);

        pedestal.name = name + "_ReadPoint";
    }

    private static void CreateNpc(Material npcMaterial)
    {
        GameObject npc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        npc.name = "Archive_Keeper_NPC";
        npc.transform.position = new Vector3(9f, 1f, -4f);
        npc.GetComponent<Renderer>().sharedMaterial = npcMaterial;

        CapsuleCollider collider = npc.GetComponent<CapsuleCollider>();
        collider.isTrigger = true;
        collider.radius = 2.2f;
        collider.height = 3.4f;

        NPC script = npc.AddComponent<NPC>();
        npc.AddComponent<InteractableHighlight>();
        SetString(script, "npcName", "Хранитель архива");
        SetString(script, "greeting", "Ты ищешь выход? Сначала найди записи смотрителя. Без них дверь не разблокируется.");
        SetString(script, "firstAnswer", "Я найду все страницы.");
        SetString(script, "secondAnswer", "Почему дверь закрыта?");
        SetString(script, "firstReaction", "Хорошо. Их всего три, все лежат в пределах архива.");
        SetString(script, "secondReaction", "Так настроил старый смотритель. Он хотел, чтобы посетитель сначала разобрался, что здесь случилось.");
    }

    private static void SetString(Object target, string field, string value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(field).stringValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetInt(Object target, string field, int value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(field).intValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetBool(Object target, string field, bool value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(field).boolValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetObject(Object target, string field, Object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
