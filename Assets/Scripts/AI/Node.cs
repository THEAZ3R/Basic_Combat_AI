using System.Collections.Generic;

namespace BehaviorTree
{
    public enum NodeState
    {
        RUNNING,
        SUCCESS,
        FAILURE
    }
    public abstract class Node
    {
        protected NodeState state;
        public Node parent;
        protected List<Node> children = new List<Node>();
        private Dictionary<string, object> dataContext = new
        Dictionary<string, object>();
        public Node()
        {
            parent = null;
        }
        public Node(List<Node> children)
        {
            foreach (Node child in children)
                _Attach(child);
        }
        private void _Attach(Node node)
        {
            node.parent = this;
            children.Add(node);
        }
        public abstract NodeState Evaluate();
        public void SetData(string key, object value)
        {
            dataContext[key] = value;
        }
        public object GetData(string key)
        {
            object value = null;
            if (dataContext.TryGetValue(key, out value))
                return value;
            Node node = parent;
            while (node != null)
            {
                value = node.GetData(key);
                if (value != null)
                    return value;
                node = node.parent;
            }
            return null;

        }
        public bool ClearData(string key)
        {
            if (dataContext.ContainsKey(key))
            {
                dataContext.Remove(key);
                return true;
            }
            Node node = parent;
            while (node != null)
            {
                bool cleared = node.ClearData(key);
                if (cleared)
                    return true;
                node = node.parent;
            }
            return false;
        }
        public void SetDataAtRoot(string key, object value)
        {
            Node root = this;
            while (root.parent != null)
                root = root.parent;
            root.SetData(key, value);
        }
        public NodeState State { get => state; }
    }
}