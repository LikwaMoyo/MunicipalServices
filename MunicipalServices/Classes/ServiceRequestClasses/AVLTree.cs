namespace MunicipalServices.Classes.ServiceRequest
{
    /// <summary>
    /// AVL Tree Node class
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class AVLNode<T> where T : IComparable<T>
    {
        /// <summary>
        /// Store the data of the node
        /// </summary>
        public T Data { get; set; }

        /// <summary>
        /// Store reference to the left child node
        /// </summary>
        public AVLNode<T>? Left { get; set; }

        /// <summary>
        /// Store reference to the right child node
        /// </summary>
        public AVLNode<T>? Right { get; set; }

        /// <summary>
        /// Store the height of the node
        /// </summary>
        public int Height { get; set; }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Default constructor for AVLNode
        /// </summary>
        /// <param name="data"></param>
        public AVLNode(T data)
        {
            Data = data;
            Height = 1;
        }
    }

    //---------------------------------------------------------------------//
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class AVLTree<T> where T : IComparable<T>
    {
        /// <summary>
        /// Store the root node of the AVL Tree
        /// </summary>
        public AVLNode<T>? Root { get; private set; }

        /// <summary>
        /// Method to insert a value into the AVL Tree
        /// </summary>
        /// <param name="value"></param>
        public void Insert(T value)
        {
            Root = InsertRec(Root, value);
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Method to insert a value recursively and balance the tree
        /// </summary>
        /// <param name="node"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private AVLNode<T> InsertRec(AVLNode<T>? node, T value)
        {
            if (node == null) return new AVLNode<T>(value);

            if (value.CompareTo(node.Data) < 0)
                node.Left = InsertRec(node.Left, value);
            else if (value.CompareTo(node.Data) > 0)
                node.Right = InsertRec(node.Right, value);
            else
                return node; // duplicates not allowed

            node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));

            int balance = GetBalance(node);

            // Left Left Case
            if (balance > 1 && value.CompareTo(node.Left!.Data) < 0)
                return RightRotate(node);

            // Right Right Case
            if (balance < -1 && value.CompareTo(node.Right!.Data) > 0)
                return LeftRotate(node);

            // Left Right Case
            if (balance > 1 && value.CompareTo(node.Left!.Data) > 0)
            {
                node.Left = LeftRotate(node.Left);
                return RightRotate(node);
            }

            // Right Left Case
            if (balance < -1 && value.CompareTo(node.Right!.Data) < 0)
            {
                node.Right = RightRotate(node.Right);
                return LeftRotate(node);
            }

            return node;
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Method to get the height of the node
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        private int GetHeight(AVLNode<T>? node) => node?.Height ?? 0;

        //---------------------------------------------------------------------//
        /// <summary>
        /// Method to get the balance factor of the node
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        private int GetBalance(AVLNode<T>? node) => node == null ? 0 : GetHeight(node.Left) - GetHeight(node.Right);

        ///---------------------------------------------------------------------//
        /// <summary>
        /// Method to perform right rotation
        /// </summary>
        /// <param name="y"></param>
        /// <returns></returns>
        private AVLNode<T> RightRotate(AVLNode<T> y)
        {
            AVLNode<T> x = y.Left!;
            AVLNode<T>? T2 = x.Right;

            x.Right = y;
            y.Left = T2;

            y.Height = Math.Max(GetHeight(y.Left), GetHeight(y.Right)) + 1;
            x.Height = Math.Max(GetHeight(x.Left), GetHeight(x.Right)) + 1;

            return x;
        }

        ///---------------------------------------------------------------------//
        /// <summary>
        /// Method to perform left rotation
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        private AVLNode<T> LeftRotate(AVLNode<T> x)
        {
            AVLNode<T> y = x.Right!;
            AVLNode<T>? T2 = y.Left;

            y.Left = x;
            x.Right = T2;

            x.Height = Math.Max(GetHeight(x.Left), GetHeight(x.Right)) + 1;
            y.Height = Math.Max(GetHeight(y.Left), GetHeight(y.Right)) + 1;

            return y;
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Method to perform in-order traversal of the AVL Tree
        /// </summary>
        /// <returns></returns>
        public List<T> InOrderTraversal()
        {
            List<T> result = new List<T>();
            InOrderRec(Root, result);
            return result;
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Method to perform in-order traversal recursively
        /// </summary>
        /// <param name="node"></param>
        /// <param name="result"></param>
        private void InOrderRec(AVLNode<T>? node, List<T> result)
        {
            if (node == null) return;
            InOrderRec(node.Left, result);
            result.Add(node.Data);
            InOrderRec(node.Right, result);
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Method to search for a value in the AVL Tree
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public T Search(T value)
        {
            var node = SearchRec(Root, value);
            return node != null ? node.Data : default(T)!; // use ! if T is reference to silence warnings
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Method to search for a value recursively
        /// </summary>
        /// <param name="node"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private AVLNode<T>? SearchRec(AVLNode<T>? node, T value)
        {
            if (node == null) return null;

            int cmp = value.CompareTo(node.Data);
            if (cmp == 0) return node;
            if (cmp < 0) return SearchRec(node.Left, value);
            return SearchRec(node.Right, value);
        }

    }
}
//---------------------------------------------[...]---------------------------------------------//