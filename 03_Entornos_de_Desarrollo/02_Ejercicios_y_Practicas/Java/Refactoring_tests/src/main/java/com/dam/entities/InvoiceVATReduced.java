package com.dam.entities;

public class InvoiceVATReduced extends Invoice
{
    @Override
    public double getAmountVAT()
    {
        return getAmount()*1.10;
    }
}
