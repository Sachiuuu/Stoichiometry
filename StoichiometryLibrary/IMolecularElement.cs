/*
 * File Name: IMolecularElement.cs
 * Student Name: Daniel Diaz, David Bonilla
 * Student ID: 1231950
 * 
 * File Description: Extension of IElement including the element’s multiplicity in a formula
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoichiometryLibrary
{
    public class IMolecularElement : IElement
    {
        public ushort Multiplier { get; } // Read-only unsigned 16-bit integer property that contains an element's multiplicity in a molecular formula
    }
}
