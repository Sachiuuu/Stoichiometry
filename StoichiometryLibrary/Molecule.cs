/*
 * File Name: Molecule.cs
 * Student Name: Daniel Diaz, David Bonilla
 * Student ID: 1231950
 * 
 * File Description: An instance of this calss represents a chemical molecule. This file will be 
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StoichiometryLibrary
{
    public class Molecule
    {
        private string formula; // The chemical formula of the molecule, e.x: "H2O" for water
        private bool isValid; // A boolean indicating whether the molecule is valid or not, this is determined by the parser when the formula is set
        private List<IMolecularElement> composition; // A list of the elements that make up the molecule, this is populated by the parser when the formula is set

        public Molecule() { Formula = ""; } // Default constructor that initializes the formula to an empty string

        // Constructor that takes a string formula as a parameter and sets the Formula property
        public Molecule(string formula)
        {
            Formula = formula;
        }

        // Method to validate the formula and parse it into its constituent elements, this method is called whenever the Formula property is set
        public string Formula
        {
            get { return formula; } // Getter for the formula property
            set{ formula = value; ValidateAndParse(); } // Setter for the formula property, it sets the formula and then calls the ValidateAndParse method to validate and parse the formula
        }

        public bool Valid => isValid; // Read-only property that indicates whether the molecule is valid or not

        /*
         * CalcMass method that returns a double that is the total mass of the molecule 
         * described by Formula if the formula is valid. The method must throw an
         * InvalidOperationException if the current Formula is invalid
         */
        public double CalcMass()
        {
            if (!isValid)
            {
                throw new InvalidOperationException("Calculation for Mass is wrong/invalid!"); // Throwing an exception if the molecule is not valid 
            }
            return composition.Sum(e => e.AtomicMass * e.Multiplier); // Calculating the molecular mass by summing the atomic masses of each element multiplied by its multiplier
        }

        /*
         * Method that returns an IEnumerable<IMolecularElement> that represents the composition of the molecule described by Formula if the formula is valid.
         * The method must throw an InvalidOperationException if the current Formula is invalid
         */
        public IEnumerable<IMolecularElement> GetComposition()
        {
            if (!isValid)
            {
                throw new InvalidOperationException("Formula is not valid.");
            }
            return composition;
        }

        /*
         * VakidateAndParse method that validates the formula and parses it into its constituent elements, this method is called whenever the Formula property is set.
         * The method must set the isValid field to true if the formula is valid, and false if it is not. If the formula is valid, it must also populate the composition
         * field with the elements that make up the molecule.
         */
        private void ValidateAndParse()
        {
            composition = new List<IMolecularElement>(); // Initializing the composition list
            isValid = false; // Setting isValid to false by default, it will be set to true if the formula is valid

            // Rule #1: Must not be null or empty and may not include any whitespace characters
            if (string.IsNullOrWhiteSpace(formula))
            {
                return; // If the formula is null, empty, or whitespace, it is not valid, so we return early
            }
            if(formula.Any(Char.IsWhiteSpace))
            {
                return; // If the formula contains any whitespace, it is not valid, so we return early
            }

            /*Rule #2: Must consist only of:
             *  element symbols as provided in the data file PeriodicTableCSV.csv - note that a valid
             *      symbol always starts with an uppercase letter which may be followed by one or more
             *      lowercase letters[e.g.S, Ar or Uut
             *  numeric subscripts which are positive integer values with any number of digits
             *  properly paired round parentheses like ‘(’ and ‘)’, but any formula containing nested
             *      parentheses should be considered invalid
            */
            if(!Regex.IsMatch(formula, @"^[A-Za-z0-9()]+$"))
            {
                return; // If the formula contains any characters other than letters, digits, or parentheses, it is not valid, so we return early
            }

            /*
             * Rule #3: Must begin with either a symbol or an opening parenthesis ‘(‘, but not with a numeric subscript
             */
            if (!char.IsUpper(formula[0]) && formula[0] != '(')
            {
                return; // If the formula does not start with an uppercase letter or an opening parenthesis, it is not valid, so we return early
            }

            // Try and catch block to attempt to parse the formula, if an exception is thrown during parsing, we catch it and set isValid to false
            try
            {
                ParseFormula(formula, 1);
                isValid = true; // If we successfully parse the formula, we set isValid to true
            }
            catch
            {
                isValid = false; // If an exception is thrown during parsing, we set isValid to false
            }
        }

        /*
         * ParseFormula method that takes a string formula and an integer multiplier as parameters, this method is called recursively to parse the formula and populate the composition list.
         */
        private void ParseFormula(string formula, int multiplier)
        {
            int index = 0; // Initializing an index variable to keep track of our position in the formula string

            // Looping through the formula string until we reach the end of it
            while (index < formula.Length)
            {
                char currentChar = formula[index]; // Getting the current character at the index position

                // If the current character is an uppercase letter, it indicates the start of an element symbol
                if (currentChar == '(')
                {
                    // Finding the closing parenthsis
                    int closingIndex = formula.IndexOf(')', index);

                    if(closingIndex == -1)
                    {
                        throw new FormatException("Mismatched parentheses in formula."); // If there is no closing parenthesis, we throw a FormatException
                    }

                    string innerFormula = formula.Substring(index + 1, closingIndex - index - 1); // Getting the inner formula between the parentheses

                    /*
                     * Rule #4: A pair of parentheses may only be used to bracket a valid sub-formula consisting of a sequence of symbols and their subscripts [ e.g. (NH4) ].
                     * A valid sub-formula is one that adheres to all the validation rules with one exception: for this implementation, a sub-formula may not contain 
                     * parentheses. In other words, any formula with nested parentheses will be invalid [ e.g. NaRb5(PuO4(OH)2)2 is invalid]
                     */
                    if(innerFormula.Contains("("))
                    {
                        throw new Exception("Nested parentheses are not allowed in the formula."); // We throw an exception because nested parentheses are not allowed
                    }

                    index = closingIndex + 1; // Moving the index to the position after the closing parenthesis
                    int submultiplier = GetNumberAt(formula, ref index); // Getting the multiplier for the sub-formula, if there is no number, it will return 1 by default

                    ParseFormula(innerFormula, multiplier * submultiplier); // Recursively calling ParseFormula to parse the inner formula, and multiplying the multiplier by the submultiplier
                }
                else if(char.IsUpper(currentChar))
                {
                    string symbol = currentChar.ToString(); // Initializing the symbol variable with the uppercase letter
                    index++; // Moving the index to the next position

                    // Checking for lowercase letters that may follow the uppercase letter to complete the element symbol
                    while (index < formula.Length && char.IsLower(formula[index]))
                    {
                        symbol += formula[index]; // Adding the lowercase letter to the symbol
                        index++; // Moving the index to the next position
                    }

                    IElement periodicElement = PeriodicTable.FindElementBySymbol(symbol); // Getting the element from the periodic table using the symbol

                    if (periodicElement == null)
                    {
                        throw new Exception($"Element with symbol '{symbol}' not found in the periodic table."); // If the element is not found, we throw an exception
                    }

                    int count = GetNumberAt(formula, ref index); // Getting the count of the element, if there is no number, it will return 1 by default

                    AddToComposition(periodicElement, (ushort)(count * multiplier)); // Adding the element to the composition list with the appropriate multiplier and cast to ushort
                }
                else
                {
                    throw new Exception($"Unexpected character '{currentChar}' in formula."); // If the current character is not an uppercase letter or '(', we throw an exception
                }
            }
        }

        /*
         * GetNumberAt method that takes a string formula and a reference to an integer index as parameters, this method is used to extract a number from the formula starting at the given index.
         */
        private int GetNumberAt(string s, ref int index)
        {
            // Checking if the current index is within the bounds of the string and if the character at the index is a digit
            if (index >= s.Length | !char.IsDigit(s[index]))
            {
                return 1; // If there is no number at the current index, we return 1 by default
            }

            string numberStr = ""; // Initializing an empty string to hold the number characters

            // Looping through the string to extract all consecutive digit characters
            while (index < s.Length && char.IsDigit(s[index]))
            {
                numberStr += s[index]; // Adding the digit character to the number string
                index++; // Moving the index to the next position
            }

            return int.Parse(numberStr); // Parsing the number string to an integer and returning it
        }

        /*
         * AddToComposition method that takes an IElement and a ushort totalMultiplier as parameters, this method is used to add an element to the composition list with the appropriate multiplier.
         */
        private void AddToComposition(IElement element, ushort totalMultiplier)
        {
            var existingElement = composition.FirstOrDefault(e => e.Symbol == element.Symbol); // Checking if the element already exists in the composition list

            // If the element already exists, we need to update its multiplier
            if (existingElement != null)
            {
                // Checking if the existing element is of type Element to update its multiplier
                if (existingElement is Element internalElement)
                {
                    internalElement.Multiplier += totalMultiplier; // Updating the multiplier of the existing element
                }
            }
            else
            {
                composition.Add(new Element(element, totalMultiplier)); // If the element does not exist, we create a new Element instance and add it to the composition list
            }
        }
    }
}
