using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] GameObject poolObject;
    [SerializeField] int numToCreate = 20;
    List<GameObject> createdObjects = new(); //stores all active + inactive pooled objects
    int index; //keep track of where we last looked

    private void Awake() {
        for (int i = 0; i < numToCreate; i++) { 
            CreateObject(); //precreate inactive explosions before game starts (to be used later)
        }
    }

    GameObject CreateObject() { 
        GameObject createdObject = Instantiate(poolObject, transform); // instantiates prefab, parents under gameobject
        createdObjects.Add(createdObject); //adds new object to pool list
        return createdObject; 
    }

    public GameObject GetObject() { //called when you want explosion
        for (int i = 0; i < createdObjects.Count; i++) { //loops thru entire pool
            if (createdObjects[index].activeInHierarchy == false) { //checks if object is used
                return createdObjects[index];//returns first inactive object
            }

            index++; //adjust index
            if (index >= createdObjects.Count) {
                index = 0; //bring index back to beginning (prevent out of bounds)
            }
        }

        return CreateObject(); //creates object if one doesnt exist
    }
}
