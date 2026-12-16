using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proj
{
    /// <summary>
    /// Anything that can git hit by a projectile
    /// </summary>
    internal interface IShootable
    {
        /// <summary>
        /// The reaction a member of the interface should take when it's hit by a projectile
        /// </summary>
        /// <param name="projectile">the projectile in question</param>
        void OnHit(Projectile projectile);
    }
}
