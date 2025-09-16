using UnityEngine;

public class Warehouse : MonoBehaviour   // <== phải kế thừa MonoBehaviour
{
    public static Warehouse I;
    public Transform dropPoint;          // chỗ worker đứng khi nộp

    void Awake() { I = this; }
}
