using System;
using System.Collections.Generic;
using System.Text;

namespace InheritanceConstructorDemo
{
    public class Machine
    {
        public DateOnly ServiceDate {  get; set; }
        public double Effect {  get; set; }
        public Machine(DateOnly servicedate,double effect) 
        {
            ServiceDate = servicedate;
            Effect = effect;

        }
        public string BookService()
        {
            return "Manager needs to approve";
        }
    }
    public class HandHeld:Machine
    {
        public double Weight
        {
            get; set;
        }
        public HandHeld(DateOnly servicedate,double effect, double weight): base(servicedate,effect)
        {  Weight = weight; }
        public new string BookService()
        {
            return "Service Booked";
        }
    }
}
