using System;

interface IDateAndCopy
{
    object DeepCopy();

    DateTime Date { get; set; }
}