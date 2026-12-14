package com.dam.invoices.types;

public class InvoiceSuperReducedVAT extends Invoice
{
    @Override
    public double getAmountVAT()
    {
        return getAmount()*1.04;
    }
}
