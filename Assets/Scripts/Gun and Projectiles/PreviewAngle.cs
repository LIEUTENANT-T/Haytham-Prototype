using UnityEngine;

public class PreviewAngle : MonoBehaviour ///---THIS SCRIPT INSTANTIATES THE PREFAB LASER USED TO INDICATE REFLECTION ANGLES---
{

    public GameObject indicatorPrefab; //The prefab of the indicator laser

    // Update is called once per frame
    void Update()
    {
        GameObject preview = Instantiate(indicatorPrefab, this.transform); //Instantiate the laser prefab

    }
}
