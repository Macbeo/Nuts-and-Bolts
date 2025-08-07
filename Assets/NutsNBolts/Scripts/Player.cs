using System.Collections;
using System.Collections.Generic;
using NutsNBolts.Scripts;
using UnityEngine;

public class Player : Character, IAnimal, IObject
{
   protected override void Move()
   {
      Debug.Log("Player Move");
   }

   public string GetName()
   {
      return name;
   }

   public void Eat()
   {
      Debug.Log("Player Eat");
   }

   public void Fly()
   {
      
   }
   
}