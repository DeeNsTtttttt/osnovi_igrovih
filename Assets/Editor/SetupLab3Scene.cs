using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SetupLab3Scene
{
    private const string ScenePath = "Assets/Scenes/Lab3_FPS.unity";

    [MenuItem("Lab3/Build FPS Demo Scene")]
    public static void BuildSceneFromTopMenu()
    {
        BuildScene();
    }

    [MenuItem("Tools/Lab3/Build FPS Demo Scene")]
    public static void BuildSceneFromToolsMenu()
    {
        BuildScene();
    }

    public static void BuildScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "Lab3_FPS";

        Material floorMaterial = CreateMaterial("Floor_Mat", new Color(0.25f, 0.28f, 0.25f));
        Material wallMaterial = CreateMaterial("Wall_Mat", new Color(0.45f, 0.45f, 0.48f));
        Material pistolMaterial = CreateMaterial("Pistol_Mat", new Color(0.1f, 0.1f, 0.12f));
        Material rifleMaterial = CreateMaterial("Rifle_Mat", new Color(0.18f, 0.25f, 0.14f));
        Material enemyMaterial = CreateMaterial("Enemy_Mat", new Color(0.8f, 0.16f, 0.12f));
        Material healthMaterial = CreateMaterial("HealthPack_Mat", new Color(0.8f, 0.05f, 0.05f));
        Material ammoMaterial = CreateMaterial("AmmoPack_Mat", new Color(0.95f, 0.78f, 0.1f));

        CreateEnvironment(floorMaterial, wallMaterial);
        CreateLights();

        GameObject player = CreatePlayer();
        GameObject weaponHolder = player.transform.Find("PlayerCamera/WeaponHolder").gameObject;
        GameObject pistol = CreateWeapon("Pistol", weaponHolder.transform, pistolMaterial, new Vector3(0.18f, -0.16f, 0.45f), 20f, 0.35f, 12, 48, 1.4f, 1.4f, 0.01f);
        GameObject rifle = CreateWeapon("Rifle", weaponHolder.transform, rifleMaterial, new Vector3(0.22f, -0.18f, 0.58f), 35f, 0.14f, 30, 90, 2.0f, 0.8f, 0.018f);

        WeaponSwitcher switcher = weaponHolder.AddComponent<WeaponSwitcher>();
        SetObjectArray(switcher, "weapons", new[] { pistol, rifle });

        CreateEnemies(enemyMaterial);
        CreatePickups(healthMaterial, ammoMaterial);
        CreateUI(player.GetComponent<PlayerHealth>());

        pistol.SetActive(true);
        rifle.SetActive(false);

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorUtility.DisplayDialog("Lab3", "FPS demo scene created at " + ScenePath, "OK");
    }

    private static Material CreateMaterial(string name, Color color)
    {
        Directory.CreateDirectory("Assets/Generated");
        string path = "Assets/Generated/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(material, path);
        }

        material.color = color;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void CreateEnvironment(Material floorMaterial, Material wallMaterial)
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Arena_Floor";
        floor.transform.localScale = new Vector3(3f, 1f, 3f);
        floor.GetComponent<Renderer>().sharedMaterial = floorMaterial;

        CreateBox("Back_Wall", new Vector3(0f, 1.5f, 15f), new Vector3(30f, 3f, 1f), wallMaterial);
        CreateBox("Left_Wall", new Vector3(-15f, 1.5f, 0f), new Vector3(1f, 3f, 30f), wallMaterial);
        CreateBox("Right_Wall", new Vector3(15f, 1.5f, 0f), new Vector3(1f, 3f, 30f), wallMaterial);
        CreateBox("Cover_01", new Vector3(-4f, 1f, 5f), new Vector3(3f, 2f, 1f), wallMaterial);
        CreateBox("Cover_02", new Vector3(5f, 1f, 8f), new Vector3(1.5f, 2f, 3f), wallMaterial);
        CreateBox("Cover_03", new Vector3(0f, 0.75f, 11f), new Vector3(4f, 1.5f, 1f), wallMaterial);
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
        light.intensity = 1.2f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    private static GameObject CreatePlayer()
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1f, -10f);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());

        CharacterController characterController = player.AddComponent<CharacterController>();
        characterController.height = 2f;
        characterController.radius = 0.5f;
        characterController.center = new Vector3(0f, 0f, 0f);

        GameObject cameraObject = new GameObject("PlayerCamera");
        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition = new Vector3(0f, 0.75f, 0f);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 70f;
        cameraObject.AddComponent<AudioListener>();
        cameraObject.tag = "MainCamera";

        GameObject weaponHolder = new GameObject("WeaponHolder");
        weaponHolder.transform.SetParent(cameraObject.transform);
        weaponHolder.transform.localPosition = new Vector3(0.35f, -0.22f, 0.65f);
        weaponHolder.transform.localRotation = Quaternion.identity;

        FPSController controller = player.AddComponent<FPSController>();
        SetObject(controller, "playerCamera", cameraObject.transform);

        player.AddComponent<PlayerHealth>();
        return player;
    }

    private static GameObject CreateWeapon(string name, Transform parent, Material material, Vector3 localPosition, float damage, float fireRate, int magazineSize, int reserveAmmo, float reloadTime, float recoil, float spread)
    {
        GameObject weapon = new GameObject(name);
        weapon.transform.SetParent(parent);
        weapon.transform.localPosition = localPosition;
        weapon.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Body";
        body.transform.SetParent(weapon.transform);
        body.transform.localPosition = Vector3.zero;
        body.transform.localScale = name == "Pistol" ? new Vector3(0.16f, 0.12f, 0.45f) : new Vector3(0.18f, 0.13f, 0.75f);
        body.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(body.GetComponent<Collider>());

        GameObject barrel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barrel.name = "Barrel";
        barrel.transform.SetParent(weapon.transform);
        barrel.transform.localPosition = new Vector3(0f, 0.02f, body.transform.localScale.z * 0.7f);
        barrel.transform.localScale = new Vector3(0.08f, 0.08f, 0.35f);
        barrel.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(barrel.GetComponent<Collider>());

        Gun gun = weapon.AddComponent<Gun>();
        SetString(gun, "weaponName", name);
        SetFloat(gun, "damage", damage);
        SetFloat(gun, "fireRate", fireRate);
        SetInt(gun, "magazineSize", magazineSize);
        SetInt(gun, "reserveAmmo", reserveAmmo);
        SetFloat(gun, "reloadTime", reloadTime);
        SetFloat(gun, "recoilAmount", recoil);
        SetFloat(gun, "spread", spread);

        return weapon;
    }

    private static void CreateEnemies(Material enemyMaterial)
    {
        Vector3[] positions =
        {
            new Vector3(-6f, 1f, 8f),
            new Vector3(0f, 1f, 13f),
            new Vector3(6f, 1f, 7f),
            new Vector3(3f, 1f, 11f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Cube);
            enemy.name = "Enemy_Target_" + (i + 1);
            enemy.transform.position = positions[i];
            enemy.transform.localScale = new Vector3(1f, 2f, 1f);
            enemy.GetComponent<Renderer>().sharedMaterial = enemyMaterial;
            enemy.AddComponent<EnemyTarget>();
            enemy.AddComponent<EnemyTouchDamage>();
        }
    }

    private static void CreatePickups(Material healthMaterial, Material ammoMaterial)
    {
        GameObject health = GameObject.CreatePrimitive(PrimitiveType.Cube);
        health.name = "HealthPack";
        health.transform.position = new Vector3(-8f, 0.35f, 2f);
        health.transform.localScale = Vector3.one * 0.7f;
        health.GetComponent<Renderer>().sharedMaterial = healthMaterial;
        health.GetComponent<Collider>().isTrigger = true;
        health.AddComponent<HealthPack>();

        GameObject ammo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ammo.name = "AmmoPack";
        ammo.transform.position = new Vector3(8f, 0.35f, 2f);
        ammo.transform.localScale = Vector3.one * 0.7f;
        ammo.GetComponent<Renderer>().sharedMaterial = ammoMaterial;
        ammo.GetComponent<Collider>().isTrigger = true;
        ammo.AddComponent<AmmoPack>();
    }

    private static void CreateUI(PlayerHealth playerHealth)
    {
        GameObject uiObject = new GameObject("Lab3UI");
        Lab3UI ui = uiObject.AddComponent<Lab3UI>();
        ui.SetHealth(playerHealth.CurrentHealth, playerHealth.MaxHealth);
    }

    private static void SetString(Object target, string field, string value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(field).stringValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetFloat(Object target, string field, float value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(field).floatValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetInt(Object target, string field, int value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(field).intValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetObject(Object target, string field, Object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetObjectArray(Object target, string field, Object[] values)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(field);
        property.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
        {
            property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
