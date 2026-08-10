using LeetCode.Utils;

namespace MaiorAreaArmazenarAgua;
public static class ManualResolver {

    public static (int maxArea, int betterL, int betterR) Resolver(int[] array)
    {


        // Condições de saída sem precisar de processamento
        if (array.Length < 2)
        {
            return (0, -1, -1);
        }

        


        ConsoleStepPrinter.Section("Manual (dois ponteiros)");

        int tm = array.Length;
        int maxArea = 0;
        int leftP = 0;
        int rightP = tm - 1;

        int betterL = 0;
        int betterR = 0;
        var step = 1;

        // loop through the array while (leftP < rightP)
        while (leftP < rightP)
        {
            int width = rightP - leftP;
            int height = Math.Min(array[leftP], array[rightP]);
            int area = width * height;

            ConsoleStepPrinter.PrintArray(array, leftP, rightP);
            ConsoleStepPrinter.Step(step++, $"largura={width}, altura=min({array[leftP]}, {array[rightP]})={height}, área={area}");

            // Armazena a melhor área encontrada e os índices correspondentes
            if (area > maxArea)
            {
                betterL = leftP;
                betterR = rightP;
                maxArea = area;
            }

            // Move o ponteiro do lado mais baixo, pois é ele quem limita a altura (transbordamento)
            if (array[leftP] < array[rightP])
            {
                leftP++;
            }
            else
            {
                rightP--;
            }

        }

        return (maxArea, betterL, betterR);
    }   

}