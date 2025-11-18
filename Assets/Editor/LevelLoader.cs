using UnityEditor;
using UnityEngine;

public class LevelLoader : EditorWindow
{
    private LevelObject selectedObject;

    [MenuItem("Window/Level Loader")] // localisation du bouton dans l'interface
    public static void OpenWindow() // Methode appelee quand on clique sur le bouton de l'interface
    {
        LevelLoader window = GetWindow<LevelLoader>(); // Recuperer/Ouvrir la fenetre
        window.titleContent = new GUIContent("Level Loader"); // Changer le titre
    }

    private void OnGUI()
    {
        // Afficher le champ de selection d'objet
        selectedObject = (LevelObject) EditorGUILayout.ObjectField(selectedObject, typeof(LevelObject));

        // Afficher le bouton de chargement de niveau
        if (GUILayout.Button("Load level"))
        {
            // On trouve le BoardManager dans la scène pour le filer le niveau
            FindObjectOfType<BoardManager>().LoadLevel(selectedObject);
        }
        
    }
}
