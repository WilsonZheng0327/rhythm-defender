using UnityEngine;
using UnityEditor;

namespace DialogueEditor
{
    [CustomEditor(typeof(ConversationManager))]
    public class ConversationManagerEditor : Editor
    {
        private const string PREVIEW_TEXT = "Placeholder text. This image acts as a preview of the in-game GUI.";
        private const float BOX_HEIGHT = 75;
        private const float BUFFER = 15;
        private const float ICON_SIZE = 50;
        private const float OPTION_HEIGHT = 35;
        private const float OPTION_BUFFER = 5;
        private const float OPTION_TEXT_BUF_Y = 10;

        SerializedProperty BackgroundImageProperty;
        SerializedProperty BackgroundImageSlicedProperty;
        SerializedProperty OptionImageProperty;
        SerializedProperty OptionImageSlicedProperty;
        SerializedProperty ScrollTextProperty;
        SerializedProperty ScrollTextSpeedProperty;
        SerializedProperty AllowMouseInteractionProperty;

        // Added
        SerializedProperty SpaceBarPromptProperty;

        private void OnEnable()
        {
            BackgroundImageProperty = serializedObject.FindProperty("BackgroundImage");
            BackgroundImageSlicedProperty = serializedObject.FindProperty("BackgroundImageSliced");
            OptionImageProperty = serializedObject.FindProperty("OptionImage");
            OptionImageSlicedProperty = serializedObject.FindProperty("OptionImageSliced");
            ScrollTextProperty = serializedObject.FindProperty("ScrollText");
            ScrollTextSpeedProperty = serializedObject.FindProperty("ScrollSpeed");
            AllowMouseInteractionProperty = serializedObject.FindProperty("AllowMouseInteraction");

            // Add this line to expose the missing field
            SpaceBarPromptProperty = serializedObject.FindProperty("SpaceBarPrompt");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            ConversationManager t = (ConversationManager)target;

            RenderPreviewImage(t);

            // Gap for preview image
            EditorGUILayout.BeginVertical();
            GUILayout.Space(BOX_HEIGHT + OPTION_BUFFER + OPTION_HEIGHT);
            EditorGUILayout.EndVertical();

            // Background image
            GUILayout.Label("Dialogue Image Options", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(BackgroundImageProperty);
            EditorGUILayout.PropertyField(BackgroundImageSlicedProperty); 
            EditorGUILayout.Space();

            // Option image
            GUILayout.Label("Dialogue Image Options", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(OptionImageProperty);
            EditorGUILayout.PropertyField(OptionImageSlicedProperty);
            EditorGUILayout.Space();

            // Text options
            GUILayout.Label("Text options", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(ScrollTextProperty);
            if (t.ScrollText)
                EditorGUILayout.PropertyField(ScrollTextSpeedProperty);
            EditorGUILayout.Space();

            // Interaction options
            GUILayout.Label("Interaction options", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(AllowMouseInteractionProperty);
            EditorGUILayout.Space();

            // Prompt options (added section)
            GUILayout.Label("Prompt Elements", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(SpaceBarPromptProperty);
            EditorGUILayout.Space();

            serializedObject.ApplyModifiedProperties();
        }

        private void RenderPreviewImage(ConversationManager t)
        {
            Rect contextRect = EditorGUILayout.GetControlRect();

            Rect boxRect;
            float width = contextRect.width * 0.75f;
            float height = BOX_HEIGHT;
            boxRect = new Rect(contextRect.x + contextRect.width * 0.125f, contextRect.y + 10, width, height);

            if (t.BackgroundImage == null)
            {
                EditorGUI.DrawRect(boxRect, Color.black);
            }
            else
            {
                if (t.BackgroundImageSliced)
                {
                    GUIStyle style = new GUIStyle();
                    RectOffset ro = new RectOffset(
                        (int)t.BackgroundImage.border.w,
                        (int)t.BackgroundImage.border.y,
                        (int)t.BackgroundImage.border.x,
                        (int)t.BackgroundImage.border.z
                    );
                    style.border = ro;
                    style.normal.background = t.BackgroundImage.texture;
                    EditorGUI.LabelField(boxRect, "", style);
                }
                else
                {
                    GUI.DrawTexture(boxRect, t.BackgroundImage.texture);
                }
            }

            float difference = BOX_HEIGHT - ICON_SIZE;
            Rect iconRect = new Rect(boxRect.x + BUFFER, boxRect.y + difference * 0.5f, ICON_SIZE, ICON_SIZE);
            EditorGUI.DrawRect(iconRect, Color.white);
            Rect tmpt = new Rect(iconRect);
            tmpt.x += 2f;
            tmpt.y += ICON_SIZE * 0.1f;
            EditorGUI.LabelField(tmpt, "<Icon>");

            float text_x = iconRect.x + iconRect.width + difference * 0.5f;
            float text_wid = (boxRect.x + boxRect.width - difference * 0.5f) - text_x;
            Rect textRect = new Rect(text_x, iconRect.y, text_wid, ICON_SIZE);
            GUIStyle textStyle = new GUIStyle
            {
                normal = { textColor = Color.white },
                wordWrap = true,
                clipping = TextClipping.Clip
            };
            EditorGUI.LabelField(textRect, PREVIEW_TEXT, textStyle);

            float option_wid = boxRect.width * 0.8f;
            float option_x = boxRect.x + boxRect.width * 0.1f;
            Rect optionRect = new Rect(option_x, boxRect.y + boxRect.height + OPTION_BUFFER, option_wid, OPTION_HEIGHT);
            Rect optionTextRect = new Rect(optionRect)
            {
                x = optionRect.x + optionRect.width * 0.4f,
                y = optionRect.y + OPTION_TEXT_BUF_Y
            };

            if (t.OptionImage == null)
            {
                EditorGUI.DrawRect(optionRect, Color.black);
            }
            else
            {
                if (t.OptionImageSliced)
                {
                    GUIStyle style = new GUIStyle();
                    RectOffset ro = new RectOffset(
                        (int)t.OptionImage.border.w,
                        (int)t.OptionImage.border.y,
                        (int)t.OptionImage.border.x,
                        (int)t.OptionImage.border.z
                    );
                    style.border = ro;
                    style.normal.background = t.OptionImage.texture;
                    EditorGUI.LabelField(optionRect, "", style);
                }
                else
                {
                    GUI.DrawTexture(optionRect, t.OptionImage.texture, ScaleMode.StretchToFill);
                }
            }

            EditorGUI.LabelField(optionTextRect, "Option.", textStyle);
        }
    }
}
