using UnityEngine;
using System;
using System.IO.Ports;
using System.Globalization;

public class SerialInput : MonoBehaviour
{
    public string portName = "COM9";      // su COM
    public int baudRate = 9600;
    public Transform targetCube;          // el cubo
    public TextMesh[] textosCaras;        // 6 textos
    public float suavizado = 5f;          // 0 = sin suavizar

    SerialPort sp;
    float[] data = new float[6];          // Ax,Ay,Az,Gx,Gy,Gz

    void Start()
    {
        if (targetCube == null) targetCube = transform;

        try
        {
            sp = new SerialPort(portName, baudRate);
            sp.ReadTimeout = 50;
            sp.DtrEnable = true;          // necesario en el Nano 33 IoT
            sp.RtsEnable = true;
            sp.Open();
        }
        catch (Exception e) { Debug.LogError(e.Message); }
    }

    void Update()
    {
        if (sp == null || !sp.IsOpen) return;
        try
        {
            if (LeerTrama(sp.ReadLine()))
            {
                InclinarCubo();
                ActualizarCaras();
            }
        }
        catch (TimeoutException) { }
    }

    bool LeerTrama(string linea)
    {
        string[] p = linea.Trim().Split(',');
        if (p.Length < 6) return false;
        for (int i = 0; i < 6; i++)
            if (!float.TryParse(p[i], NumberStyles.Float,
                CultureInfo.InvariantCulture, out data[i]))
                return false;
        return true;
    }

    void InclinarCubo()
    {
        float ax = data[0], ay = data[1], az = data[2];
        float pitch = Mathf.Atan2(ay, Mathf.Sqrt(ax * ax + az * az)) * Mathf.Rad2Deg; // HUECO 1
        float roll = Mathf.Atan2(-ax, Mathf.Sqrt(ay * ay + az * az)) * Mathf.Rad2Deg; // HUECO 2
        Quaternion obj = Quaternion.Euler(pitch, 0, roll);
        targetCube.localRotation = suavizado <= 0 ? obj :
            Quaternion.Slerp(targetCube.localRotation, obj,
            Time.deltaTime * suavizado);
    }

    void ActualizarCaras()
    {
        string[] n = { "Accel X", "Accel Y", "Accel Z",
                       "Gyro X", "Gyro Y", "Gyro Z" };
        for (int i = 0; i < 6 && i < textosCaras.Length; i++)
            if (textosCaras[i] != null)
                textosCaras[i].text = n[i] + "\n"
                    + data[i].ToString("F2", CultureInfo.InvariantCulture);
    }

    void OnApplicationQuit()
    {
        CerrarPuerto();
    }

    void OnDestroy()
    {
        CerrarPuerto();
    }

    void CerrarPuerto()
    {
        if (sp != null && sp.IsOpen) sp.Close();
    }
}
