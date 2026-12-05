
using UnityEngine;

public class DinoRotationController : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 15f;

    private Transform currentDino;

    // Menentukan dinosaurus yang sedang aktif
    public void SetCurrentDino(GameObject dino)
    {
        if (dino != null)
        {
            currentDino = dino.transform;
        }
        else
        {
            currentDino = null;
        }
    }

    // Memutar dinosaurus ke kiri
    public void RotateLeft()
    {
        RotateDino(-1);
    }

    // Memutar dinosaurus ke kanan
    public void RotateRight()
    {
        RotateDino(1);
    }

    private void RotateDino(float direction)
    {
        if (currentDino == null)
            return;

        currentDino.Rotate(
            Vector3.up,
            direction * rotationSpeed,
            Space.Self
        );
    }


    // Menghentikan kontrol pada dinosaurus yang tidak lagi terdeteksi
    public void ClearCurrentDino(GameObject dino)
    {
        if (currentDino == dino.transform)
        {
            currentDino = null;
        }
    }

}
