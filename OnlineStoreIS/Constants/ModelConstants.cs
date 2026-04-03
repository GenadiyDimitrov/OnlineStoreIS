namespace OnlineStoreIS.Constants
{
    public static class ModelConstants
    {
        #region Product
        public const int ProductNameMinLenght = 2;
        public const int ProductNameMaxLenght = 60;

        public const int ProductDescriptionMinLenght = 0;
        public const int ProductDescriptionMaxLenght = 250;

        public const double ProductPriceMin = 1;
        public const double ProductPriceMax = 3000;

        public const string ProductAddedOnDateFormat = "dd-MM-yyyy";
        #endregion
        #region Category
        public const int CategoryNameMinLenght = 3;
        public const int CategoryNameMaxLenght = 20; 
        #endregion
    }
}
