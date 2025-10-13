package com.dam.entities;

public class InvoiceVAT extends Invoice
{
    @Override
    public double getAmountVAT()
    {
        return getAmount()*1.21;
    }
}
