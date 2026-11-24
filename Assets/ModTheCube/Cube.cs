using UnityEngine;

public class Cube : MonoBehaviour
{
    public MeshRenderer Renderer;

    private Color[] pastelColors =
    {
        new Color(1.0f, 0.72f, 0.72f, 0.4f),
        new Color(0.72f, 0.88f, 1.0f, 0.4f),
        new Color(0.74f, 0.92f, 0.78f, 0.4f),
        new Color(1.0f, 0.86f, 0.60f, 0.4f)
    };

    private int sequenceIndex;
    private int colorIndex;
    private Vector3 rotationDirection = Vector3.down;

    void Start()
    {
        InvokeRepeating("ChangeAppearance", 3.0f, 3.0f);
        transform.position = new Vector3(3, 4, 1);
        transform.localScale = Vector3.one * 1.3f;

        Renderer.material.color = pastelColors[0];
    }

    void Update()
    {
        transform.Rotate(rotationDirection * 71.0f * Time.deltaTime);
    }

    void ChangeAppearance()
    {
        int newColorIndex = Random.Range(0, pastelColors.Length);
        while (newColorIndex == colorIndex)
        {
            newColorIndex = Random.Range(0, pastelColors.Length);
        }

        colorIndex = newColorIndex;
        Renderer.material.color = pastelColors[colorIndex];

        sequenceIndex++;

        if (sequenceIndex > 5)
        {
            sequenceIndex = 0;
        }

        switch (sequenceIndex)
        {
            case 0:
                rotationDirection = Vector3.down;
                break;
            case 1:
                rotationDirection = Vector3.left;
                break;
            case 2:
                rotationDirection = Vector3.back;
                break;
            case 3:
                rotationDirection = Vector3.right;
                break;
            case 4:
                rotationDirection = Vector3.up;
                break;
            case 5:
                rotationDirection = Vector3.forward;
                break;
        }
    }
}
