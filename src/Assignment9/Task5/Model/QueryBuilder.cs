namespace Task5.Model
{
    /// <summary>
    /// Implements QueryBuilder with Filter, SortBy, Join, Execute using fluent Api.
    /// </summary>
    /// <typeparam name="T1">Contains the list of product details.</typeparam>
    /// <typeparam name="T2">Contains the list of supplier details- Supplier ID, Supplier Name , Product Id.</typeparam>
    internal class QueryBuilder<T1, T2>
    {
        private Func<T1, bool>? _filter;
        private Func<T1, object>? _sort;
        private Func<T1, T2, bool>? _join;

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryBuilder{T1, T2}"/> class.
        /// </summary>
        /// <param name="productDetails">Contains list of productDetails and their details</param>
        /// <param name="supplierDetails">Contains list of supplierDetails of the productDetails</param>
        public QueryBuilder(List<T1> productDetails, List<T2> supplierDetails)
        {
            this.ProductDetails = productDetails;
            this.SupplierDetails = supplierDetails;
        }

        private List<T1> ProductDetails { get; set; }

        private List<T2> SupplierDetails { get; set; }

        /// <summary>
        /// Filters the list based on users condition.
        /// </summary>
        /// <param name="condition">lambda expression that represents a filter condition</param>
        /// <returns>Filtered output.</returns>
        public QueryBuilder<T1, T2> Filter(Func<T1, bool> condition)
        {
            this._filter = condition;
            return this;
        }

        /// <summary>
        /// Sort the list based on users condition.
        /// </summary>
        /// <param name="condition">lambda expression that represents a sorting condition</param>
        /// <returns>Sorted output.</returns>
        public QueryBuilder<T1, T2> SortBy(Func<T1, object> condition)
        {
            this._sort = condition;
            return this;
        }

        /// <summary>
        /// Joins collection 1 and collection 2 based on the given condition
        /// </summary>
        /// <param name="condition">lambda expression that represents a join condition</param>
        /// <returns>Joined Collection</returns>
        public QueryBuilder<T1, T2> Join(Func<T1, T2, bool> condition)
        {
            this._join = condition;
            return this;
        }

        /// <summary>
        /// Executes the built query
        /// </summary>
        /// <returns>Returns Object of executed query</returns>
        public IEnumerable<object> Execute()
        {
            var filtered = this._filter != null ? this.ProductDetails.Where(this._filter) : this.ProductDetails;
            var sorted = this._sort != null ? filtered.OrderBy(this._sort) : filtered;
            IEnumerable<object> joined = this._join != null ?
                                from item1 in sorted
                                from item2 in this.SupplierDetails
                                where this._join(item1, item2)
                                select (object)(item1, item2) :
                                (IEnumerable<object>)sorted;
            return joined;
        }
    }
}