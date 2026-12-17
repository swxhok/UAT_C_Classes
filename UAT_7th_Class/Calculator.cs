using System;

namespace UAT_7th_Class;

// ==========================================
// LAB 7: CALCULATOR CLASS
// ==========================================
// Challenge 1: Uses 'double' for Number1 and Number2 so both whole numbers and decimals are supported.
public class Calculator(double number1, double number2)
{
    // --- Properties ---
    public double Number1 { get; set; } = number1;
    public double Number2 { get; set; } = number2;

    // --- Methods ---
    public double Add()
    {
        return Number1 + Number2;
    }

    public double Minus()
    {
        return Number1 - Number2;
    }

    public double Multiply()
    {
        return Number1 * Number2;
    }

    public double Divide()
    {
        if (Number2 == 0)
        {
            throw new DivideByZeroException("Cannot divide by zero.");
        }

        return Number1 / Number2;
    }

    public double Power()
    {
        return Math.Pow(Number1, Number2);
    }
}

