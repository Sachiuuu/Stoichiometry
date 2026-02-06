/*
* File Name: PeriodicTable.cs
* Student Name: Daniel Diaz, David Bonilla
* Student ID: 1231950
* 
* File Description: A public interface for a hidden type representing an element of the periodic table
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using System.Security.Cryptography.X509Certificates;


namespace StoichiometryLibrary
{
    static class PeriodicTable
    {
        private static List<IElement> _elements; //Creating a list to hold the elements of the periodic table

        //Creating a public property to access the elements of the periodic table, it returns an IEnumerable of IElement,
        //that guarantees that the elements can be accessed but not modified, and it loads the elements if they haven't been loaded yet.
        public static IEnumerable<IElement> Elements
        {
            get
            {
                if (_elements == null) //Cjhecking if the elements have been loaded, if not, it calls the LoadElements method to load them from the CSV file.
                {
                    LoadElements(); //Loading the elements from the CSV file
                }
                return _elements; //Returning the list of elements as an IEnumerable
            }
        }

        /*
         * LoadElements Method that reads the chemical elements from a CSV File, checks if the file and path exist, and if they do, it will map the CSV headers to properties
         * of the Element class, and then it will read the records from the CSV file and add them to the _elements list. If the file or path does not exist, it will throw a FileNotFoundException.
         * 
         * IMPORTANT NOTE: The CSV file is located on the same folder as the excutable, meaning that is located on the Stoichiometry Project folder , and it is named "PeriodicTable.csv"
         */
        private static void LoadElements()
        {
            _elements = new List<IElement>(); //Initializing the list of elements

            string filePath = "PeriodicTable.csv"; //Path to the CSV file containing the elements of the periodic table

            //Cehcking if the file is on the correct path, in case it is not, it will look on the parent directory
            if (!File.Exists(filePath))
            {
                filePath = "../../PeriodicTable.csv"; //Updating the path to look on the parent directory

                if (!File.Exists(filePath)) //Checking if the file exists on the parent directory, if not, it will throw a FileNotFoundException
                {
                    throw new FileNotFoundException("The file PeriodicTable.csv was not found in the current or parent directory.");
                }

                try //Trying to read the CSV file, if there is any issue with the file, it will throw an exception with a message indicating the error.
                {
                    using (var reader = new StreamReader(filePath)) //Reading the CSV file using a StreamReader
                    using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture)) //Creating a CsvReader to read the CSV file, and using the invariant culture to avoid issues with different cultures
                    {
                        //Getting the records from the CSV file as dynamic objects, this allows us to access the properties of the records using their names, and it also allows us to handle any
                        //issues with missing or extra columns in the CSV file.
                        var records = csv.GetRecords<dynamic>(); 

                        //Iterating through the records
                        foreach (var record in records)
                        {
                            ushort atomicNumber = ushort.Parse(record.AtomicNumber); //Parsing the atomic number from the record, and converting it to a ushort
                            ushort period = ushort.Parse(record.Period); //Parsing the period from the record, and converting it to a ushort
                            ushort group = 0; //Initializing the group variable, and trying to parse it from the record, if it fails, it will remain as 0, which is a valid value for elements that do not belong to any group.
                            ushort.TryParse(record.Group, out group); //Trying to parse the group from the record, and converting it to a ushort, if it fails, it will remain as 0
                            double atomicMass = 0; //Initializing the atomic mass variable, and trying to parse it from the record, if it fails, it will remain as 0, which is a valid value for elements that do not have a defined atomic mass.
                            double.TryParse(record.AtomicMass, out atomicMass); //Trying to parse the atomic mass from the record, and converting it to a double, if it fails, it will remain as 0

                            var element = new Element(record.Symbol, record.Name, atomicNumber, atomicMass, period, group, 1); //Creating a new element using the properties from the record, and setting the multiplier to 1 by default
                            _elements.Add(element); //Adding the element to the list of elements
                        }

                    }
                }
                catch (Exception ex) //Catching any exception that occurs while reading the file, and throwing a new exception with a message indicating the error.
                {
                    throw new Exception($"An error occurred while reading the file: {ex.Message}");
                }
            }
        }

        //Helper method to find an element by its symbol for the molecule parser on Molecule.cs file
        public static IElement? FindElementBySymbol(string symbol)
        {
            /*
             * Returning the first element that matches the symbol, ignoring case, if no element is found, it will return null.
             * This method is used by the molecule parser to find the elements of a molecule by their symbols.
             */
            return Elements.FirstOrDefault(e => e.Symbol.Equals(symbol, StringComparison.OrdinalIgnoreCase));
        }
    }
}
