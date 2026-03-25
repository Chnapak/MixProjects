using System.Xml.XPath;

namespace Neuroscience
{
    internal class MathOperation
    {       
        //VECTOR
            //VECTOR OPERATIONS
            //VECTOR ADDITION 
            //VECTOR-CONSTANT PRODUCT
            //SCALAR PRODUCT
            //MAGNITUTE

        //VECTOR ADDITION
        public int[] VectorAddition(int[] vector_a, int[] vector_b)
        {
            if (vector_a.Length != vector_b.Length)
            {
                throw new ArithmeticException("Vectors do not contain the same amount of elements.");
            }
            else
            {
                int[] vector_final = new int[vector_a.Length];

                for (int i = 0; i < vector_a.Length; i++)
                {
                    vector_final[i] = vector_a[i] + vector_b[i];
                }

                return vector_final;
            }
        }

        public double[] VectorAddition(int[] vector_a, double[] vector_b)
        {
            if (vector_a.Length != vector_b.Length)
            {
                throw new ArithmeticException("Vectors do not contain the same amount of elements.");
            }
            else
            {
                double[] vector_final = new double[vector_a.Length];

                for (int i = 0; i < vector_a.Length; i++)
                {
                    vector_final[i] = vector_a[i] + vector_b[i];
                }

                return vector_final;
            }
        }

        public double[] VectorAddition(double[] vector_a, int[] vector_b)
        {
            if (vector_a.Length != vector_b.Length)
            {
                throw new ArithmeticException("Vectors do not contain the same amount of elements.");
            }
            else
            {
                double[] vector_final = new double[vector_a.Length];

                for (int i = 0; i < vector_a.Length; i++)
                {
                    vector_final[i] = vector_a[i] + vector_b[i];
                }

                return vector_final;
            }
        }
        public double[] VectorAddition(double[] vector_a, double[] vector_b)
        {
            if (vector_a.Length != vector_b.Length)
            {
                throw new ArithmeticException("Vectors do not contain the same amount of elements.");
            }
            else
            {
                double[] vector_final = new double[vector_a.Length];

                for(int i = 0; i<vector_a.Length; i++)
                {
                    vector_final[i] = vector_a[i] + vector_b[i];
                }

                return vector_final;
            }
        }
        //VECTOR-CONSTANT PRODUCTS
        public int[] VectorConstantProduct(int[] vector, int constant)
        {
            int[] vector_final = new int[vector.Length];

            for (int i = 0; i < vector.Length; i++)
            {
                vector_final[i] = constant * vector[i];
            }

            return vector_final;
        }
        public double[] VectorConstantProduct(int[] vector, double constant)
        {
            double[] vector_final = new double[vector.Length];

            for (int i = 0; i < vector.Length; i++)
            {
                vector_final[i] = constant * vector[i];
            }

            return vector_final;
        }
        public double[] VectorConstantProduct(double[] vector, int constant)
        {
            double[] vector_final = new double[vector.Length];

            for (int i = 0; i<vector.Length; i++)
            {
                vector_final[i] = constant * vector[i];
            }

            return vector_final;
        }

        public double[] VectorConstantProduct(double[] vector, double constant)
        {
            double[] vector_final = new double[vector.Length];

            for (int i = 0; i < vector.Length; i++)
            {
                vector_final[i] = constant * vector[i];
            }

            return vector_final;
        }
        //SCALAR PRODUCTS
        public int ScalarProduct(int[] vector_a, int[] vector_b)
        {
            if (vector_a.Length != vector_b.Length)
            {
                throw new ArithmeticException("Vectors do not contain the same amount of elements.");
            }
            else
            {
                int scalar = 0;

                for (int i = 0; i < vector_a.Length; i++)
                {
                    scalar += vector_a[i] * vector_b[i];
                }

                return scalar;
            }
        }
        public double ScalarProduct(int[] vector_a, double[] vector_b)
        {
            if (vector_a.Length != vector_b.Length)
            {
                throw new ArithmeticException("Vectors do not contain the same amount of elements.");
            }
            else
            {
                double scalar = 0;

                for (int i = 0; i < vector_a.Length; i++)
                {
                    scalar += vector_a[i] * vector_b[i];
                }

                return scalar;
            }
        }
        public double ScalarProduct(double[] vector_a, int[] vector_b)
        {
            if (vector_a.Length != vector_b.Length)
            {
                throw new ArithmeticException("Vectors do not contain the same amount of elements.");
            }
            else
            {
                double scalar = 0;

                for (int i = 0; i < vector_a.Length; i++)
                {
                    scalar += vector_a[i] * vector_b[i];
                }

                return scalar;
            }
        }
        public double ScalarProduct(double[] vector_a, double[] vector_b)
        {
            if(vector_a.Length != vector_b.Length)
            {
                throw new ArithmeticException("Vectors do not contain the same amount of elements.");
            }
            else
            {
                double scalar = 0;
                
                for (int i=0; i<vector_a.Length; i++)
                {
                    scalar += vector_a[i] * vector_b[i];
                }

                return scalar;
            }
        }
        //MAGNITUDE
        public double Magnitude(int[] vector)
        {

            double distance = 0;

            for (int i = 0; i < vector.Length; i++)
            {
                distance += vector[i] * vector[i];
            }
            distance = Math.Sqrt(distance);
            return distance;
        }
        public double Magnitude(double[] vector)
        {
            
            double distance = 0;

            for (int i = 0; i < vector.Length; i++)
            {
                distance += vector[i] * vector[i];
            }
            distance = Math.Sqrt(distance);
            return distance;
        }
        
        //MATRIX ROW
        public int[] MatrixRow(int[,] matrix,  int index)
        {
            int[] resultingMatrix = new int[matrix.GetLength(1)];
            for (int i=0; i<matrix.GetLength(1); i++)
            {
                resultingMatrix[i] = matrix[index, i];
            }
            return resultingMatrix;
        }
    }
}
