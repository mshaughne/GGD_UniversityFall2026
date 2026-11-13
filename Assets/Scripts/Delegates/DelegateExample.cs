using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelegateExample : MonoBehaviour
{
    public delegate void SimpleDelegate();

    SimpleDelegate myDelegate;

    private void Start()
    {
        myDelegate = HelloWorld;

        myDelegate();

        myDelegate = GoodbyeWorld;

        myDelegate();
    }

    void HelloWorld()
    {
        Debug.Log("Hello world!");
    }

    void GoodbyeWorld()
    {
        Debug.Log("Goodbye world!");
    }
}
