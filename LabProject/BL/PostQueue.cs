using LabProject.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabProject.BL
{
    internal class PostQueue
    {
        private Posts[] arr;
        private int front;
        private int rear;
        private int size;

        public PostQueue(int capacity = 100)
        {
            arr = new Posts[capacity];
            front = 0;
            rear = -1;
            size = 0;
        }

        public void Enqueue(Posts p)
        {
            if (size == arr.Length)
            {
                MessageBox.Show("Queue is full!");
                return;
            }

            rear = (rear + 1) % arr.Length;
            arr[rear] = p;
            size++;
        }

        public Posts Dequeue()
        {
            if (size == 0)
                return null;

            Posts p = arr[front];
            front = (front + 1) % arr.Length;
            size--;
            return p;
        }

        public int Count()
        {
            return size;
        }

        public Posts[] GetAll()
        {
            Posts[] result = new Posts[size];
            int index = front;

            for (int i = 0; i < size; i++)
            {
                result[i] = arr[index];
                index = (index + 1) % arr.Length;
            }

            return result;
        }
    }
}
