using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoOO.Models
{
    public class Pokemon
    {
        #region Propriétés
        public string Name { get; set; }
        public string Type { get; set; }
        public int Hp { get; set; }
        public int Atk { get; set; }
        public int Level { get; set; }
        public int Defense { get; set; }
        public int Speed { get; set; }
        public int SpecialAttack { get; set; }
        public int SpecialDefense { get; set; }
        #endregion

        #region Methodes Attaque TakeDamage & initHp
        public void Attack(Pokemon target)
        {
            Random random = new Random();
            int damage = Math.Max(1, random.Next(this.Atk) + 1 - target.Defense);
            target.TakeDamage(damage);
            Console.WriteLine();
            Console.WriteLine($"{this.Name} attack {target.Name} et fait {damage} damage(s)");
        }
        public void TakeDamage(int damage)
        {
            this.Hp -= damage;
        }
        public void initHp()
        {
            this.Hp = 100;
        }
        #endregion
    }
}
