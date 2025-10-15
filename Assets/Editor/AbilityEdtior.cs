using System.Collections;
using System.Collections.Generic;
using UnityEditor.Playables;
using UnityEditor;
using UnityEngine;
using System.Linq;
using static Effect;
using System;

//Custom Editor for abilities
//Allows for adding and removing individual abilities that inherit from an abstract class, and change their values within the scriptable ability



[CustomEditor(typeof(ScriptableAbility))]
public class AbilityEdtior : Editor {
    
    private ScriptableAbility ability;
    private SerializedProperty effectsProperty;
    private static Dictionary<string, Type> effectTypes;


    private void OnEnable() {
        ability = (ScriptableAbility)target;
        //The property found here is the list that is defined in ScriptableAbility.cs, specifically the SerializedReference
        effectsProperty = serializedObject.FindProperty("effects"); 

        //Uses reflection to find all classes that inherit from Effect, and assigns them to the dictionary
        effectTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(t => t.IsSubclassOf(typeof(Effect)) && !t.IsAbstract)
            .ToDictionary(t => t.Name, t => t);
    }

    public override void OnInspectorGUI() {
        //Default editor stuff, needs to go through unity default stuff first
        serializedObject.Update();

        //A label, obvious enough
        EditorGUILayout.LabelField("Effects", EditorStyles.boldLabel);

        //For each effect in the array, show the effect specific fields within it, and add a button that lets you remove it
        for (int i = 0; i < effectsProperty.arraySize; i++) {
            SerializedProperty element = effectsProperty.GetArrayElementAtIndex(i);
            element.isExpanded = EditorGUILayout.Foldout(element.isExpanded, $"Effect {i}", true);

            if (element.isExpanded) {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(element, GUIContent.none, true);

                if (GUILayout.Button("Remove Effect")) {
                    effectsProperty.DeleteArrayElementAtIndex(i);
                }

                EditorGUI.indentLevel--;
            }
        }

        EditorGUILayout.Space();

        //Button to add a new effect, 
        if (GUILayout.Button("Add New Effect")) {
            //Uses a dropdown to display all available effect types
            GenericMenu menu = new GenericMenu();
            foreach (var index in effectTypes) {
                //Display effect name and save type
                string typeName = index.Key;
                Type type = index.Value;
                menu.AddItem(new GUIContent(typeName), false, () => {
                    //Creates an instance of the effect subclass
                    var instance = Activator.CreateInstance(type);
                    //Casts the instance as an effect and adds it to the scriptable abilities list
                    ability.effects.Add((Effect)instance);
                    //Need to let Unity know Ive changed an object so it cleans up after me
                    EditorUtility.SetDirty(ability);
                });
            }
            //Opens the menu underneath
            menu.ShowAsContext();
        }
        //Apply the changes
        serializedObject.ApplyModifiedProperties();
    }
}


