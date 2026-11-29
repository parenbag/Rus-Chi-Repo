using System.Threading;
using UnityEngine;

public class DoorCase : MonoBehaviour
{
    public Animator anim;

    float timer;
    public bool _door;

   public void DoorOpen()
    {
        anim.Play("DoorOpen");

        timer = 5;
        _door = true;
    }

    public void DoorClose()
    {
        anim.Play("DoorClose");

        timer = 0;
    }


    void Start()
    {
        timer = 0;
    }

    void Update()
    {
        if(timer > 0)
        {
            timer -= Time.deltaTime;
        }
        if (timer <= 0 && _door)
        {
            DoorClose();
            _door = false;
        }
    }
}
