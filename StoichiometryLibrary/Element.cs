/*
 * File Name: Element.cs
 * Student Name: Daniel Diaz, David Bonilla
 * Student ID: 1231950
 * 
 * File Description: This is a hidden class that implements IMolecularElement (and indirectly IElement)
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace StoichiometryLibrary
{
    //Internal class representing a chemical element
    internal class Element : IMolecularElement
    {
        public new string? Symbol { get; } // Chemical symbol of the element. E.x: "H" for Hydrogen
        public string? ElementName { get; } // Full name of the element. E.x: "Hydrogen"
        public new ushort AtomicNumber { get; } // Atomic number of the element. E.x: 1 for Hydrogen
        public new double AtomicMass { get; } // Atomic mass of the element in atomic mass units (amu). E.x: 1.008 for Hydrogen
        public new ushort Period { get; } // Period (row) in the periodic table
        public new ushort Group { get; } // Group (column) in the periodic table

        // Adding the IMolecularElement property "Multiplier" due to interface implementation
        public new ushort Multiplier { get; set; } // Multiplicity of the element in a molecular formula

        // Constructor to initialize an Element object
        public Element(string symbol, string name, ushort atomicNumber, double atomicMass, ushort period, ushort group, ushort multiplier)
        {
            Symbol = symbol;
            ElementName = name;
            AtomicNumber = atomicNumber;
            AtomicMass = atomicMass;
            Period = period;
            Group = group;
            Multiplier = 1; // Making sure Multiplier is always initialized to 1
        }

        // Declaring a constructor for molecular elements with a specific multiplier
        public Element(IElement source, ushort multiplier)
        {
            Symbol = source.Symbol;
            ElementName = source.Name;
            AtomicNumber = source.AtomicNumber;
            AtomicMass = source.AtomicMass;
            Period = source.Period;
            Group = source.Group;
            Multiplier = multiplier;
        }
    }
}
