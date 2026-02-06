/*
 * File Name: IElement.cs
 * Student Name: Daniel Diaz, David Bonilla
 * Student ID: 1231950
 * 
 * File Description: A public interface for a hidden type representing an element of the periodic table
 */

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace StoichiometryLibrary
{
    public class IElement
    {
        public string? Symbol { get; } //Read only property that contains an elemen's symbol in the perdiodic table
        public string? Name { get; } //Read-only string property that contains and element's name
        public ushort AtomicNumber { get; } // Read-only unsigned 16-bit integer property that contains an element's atomic number
        public double AtomicMass { get; } //Read-only double-precision floating point property that contains an element's atomic mass
        public ushort Period { get;  } //Read-only unsigned 16-bit integer prperty that contains an element's period number on the perdiodic table
        public ushort Group { get; } //Read-only unsigned 16-bit integer property that contains an group number on the perdiodic table
    }
}
