using Final_Project;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;

namespace LabProject.BL
{
    internal class UndoStack
    {
        private const int MAX = 100;
        private ActionObject[] actions = new ActionObject[MAX];
        private int top;

        public UndoStack()
        {
            top = -1;
        }

        public bool IsEmpty()
        {
            return top == -1;
        }

        public bool IsFull()
        {
            return top == MAX - 1;
        }

        public void Push(ActionObject action)
        {
            if (IsFull())
            {
                
                return;
            }
            actions[++top] = action;
        }

        public ActionObject Pop()
        {
            if (IsEmpty())
            {
                
                return null;
            }
            return actions[top--];
        }
        public static void Undo()
        {
            ActionObject a = UndoManager.Stack.Pop();

            if (a.ActionType == "DELETE")
            {
                // Reinsert the deleted post
                string query = $@"INSERT INTO Posts 
                (post_id, user_id, username, content, resturant_name, rating, Likes,TimeStamp)
                VALUES ({a.PostData.PostID}, 
                        {UserSession.CurrentUserID},
                        '{a.PostData.Username}',
                        '{a.PostData.Content}',
                        '{a.PostData.resturant}',
                        {a.PostData.rating},
                        {a.PostData.Likes},
                        '{a.PostData.TimeStamp:yyyy-MM-dd HH:mm:ss}'
                        )";

                DatabaseHelper.Instance.Update(query);


            }
        }
        // Navigate back to previous form
        
        public int Count
        {
            get { return top + 1; }
        }
        public void Clear()
        {
            top = -1;
        }

    }
}
