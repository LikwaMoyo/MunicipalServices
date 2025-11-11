namespace MunicipalServices.Classes.ServiceRequest
{
    /// <summary>
    /// Binary Search Tree Node class
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BSTNode<T> where T : IComparable<T>
    {
        /// <summary>
        /// Store the data of the node
        /// </summary>
        public T Data { get; set; }

        /// <summary>
        /// Store reference to the left child node
        /// </summary>
        public BSTNode<T>? Left { get; set; }

        /// <summary>
        /// Store reference to the right child node
        /// </summary>
        public BSTNode<T>? Right { get; set; }

        /// <summary>
        /// Store the constructor for BSTNode
        /// </summary>
        /// <param name="data"></param>
        public BSTNode(T data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }

    //---------------------------------------------------------------------//
    /// <summary>
    /// Binary Search Tree class
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BST<T> where T : IComparable<T>
    {
        /// <summary>
        /// Store the root node of the BST
        /// </summary>
        public BSTNode<T>? Root { get; private set; }

        /// <summary>
        /// Store the constructor for BST
        /// </summary>
        /// <param name="value"></param>
        public void Insert(T value)
        {
            Root = InsertRec(Root, value);
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// 
        /// </summary>
        /// <param name="node"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private BSTNode<T> InsertRec(BSTNode<T>? node, T value)
        {
            if (node == null)
                return new BSTNode<T>(value);

            if (value.CompareTo(node.Data) < 0)
                node.Left = InsertRec(node.Left, value);
            else if (value.CompareTo(node.Data) > 0)
                node.Right = InsertRec(node.Right, value);
            // Duplicate IDs will be ignored
            return node;
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Search for a value in the BST
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public BSTNode<T>? Search(T value)
        {
            return SearchRec(Root, value);
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Search helper method
        /// </summary>
        /// <param name="node"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private BSTNode<T>? SearchRec(BSTNode<T>? node, T value)
        {
            if (node == null || node.Data.Equals(value))
                return node;

            if (value.CompareTo(node.Data) < 0)
                return SearchRec(node.Left, value);
            else
                return SearchRec(node.Right, value);
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// In-order traversal of the BST
        /// </summary>
        /// <returns></returns>
        public List<T> InOrder()
        {
            List<T> result = new List<T>();
            InOrderRec(Root, result);
            return result;
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// In-order traversal helper method
        /// </summary>
        /// <param name="node"></param>
        /// <param name="result"></param>
        private void InOrderRec(BSTNode<T>? node, List<T> result)
        {
            if (node == null) return;
            InOrderRec(node.Left, result);
            result.Add(node.Data);
            InOrderRec(node.Right, result);
        }
    }
}
//---------------------------------------------[...]---------------------------------------------//