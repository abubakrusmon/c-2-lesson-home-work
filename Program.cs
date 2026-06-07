// 1 task

// int a = Convert.ToInt32(Console.ReadLine());
// if (a > 200)
// {
//     int p = a*10/100;
//     int pr = p+a;
//     Console.WriteLine(pr);
// }
// else if ( a >= 100 && a <= 200)
// {
//     int m = a*7/100;
//     int pr2 = m+a;
//     Console.WriteLine(pr2);
// }
// else
// {
//     int n = a*5/100;
//     int pr3 = n+a;
//     Console.WriteLine(pr3);
// }


// 2 task

// int n = Convert.ToInt32(Console.ReadLine());

// int[] arr = new int[n];

// for (int i = 0; i < n; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// int product = 1;

// for (int i = 0; i < n; i++)
// {
//     product *= arr[i];
// }

// for (int i = 0; i < n; i++)
// {
//     Console.Write(arr[i]);

//     if (i < n - 1)
//     {
//         Console.Write("*");
//     }
// }

// Console.WriteLine(" = " + product);


// 3 task

// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];
// int max = a[0];
// int b = 0;
// for(int i = 0 ; i<n ; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }
// for(int i = 1 ; i<n ; i++)
// {
//     if(max < a[i])
//     {
//         max = a[i];
//         b = i;
//     }
// }
// Console.WriteLine(b);

// 4 task

// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for(int i = 0 ; i <= n-1 ; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }
// for(int i = 1 ; i <= n-1 ; i++)
// {
//     int cnt = 0;
//     for(int j = 0 ; j <= n-1 ; j++)
//     {
//         if(a[i] == a[j])
//         {
//             cnt++;
//         }
//     }
//     if(cnt == 1)
//     {
//        Console.Write(a[i] + " ");
//     }
// }
 
// Task 5

// int n = Convert.ToInt32(Console.ReadLine());
// int [] a = new int[n];
// int min = a[0];
// int b = 0;

// for(int i = 0 ; i<n ; i++)
// {
//     Convert.ToInt32(Console.ReadLine());
// }

// for(int i = 0 ; i < n ; i++)
// {
//     if (min > a[i])
//     {
//     min = a[i];
//     b = i;
//     }
// }
// Console.WriteLine(b);

// Task 6

    // int n = Convert.ToInt32(Console.ReadLine());
    // int[] a = new int[n];
    // int cnt = 0;
    // for (int i = 0 ; i<n ; i++)
    // {
    //    a[i] = Convert.ToInt32(Console.ReadLine());
    // }

    // for(int i = 1 ; i<n ; i++)
    // {
    // if (a[i] > a[i - 1] && a[i] > a[i + 1])
    // {
    //     cnt++;
    // } 
    // }
    
    // Console.WriteLine(cnt);

// Task 7

// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];
// for (int i = 0 ; i<n ; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0 ; i<n ; i++)
// {
//     if (a[i]>0 && a[i + 1] > 0 || a[i]<0 && a[i+1]<0)
//     {
//         Console.Write(a[i] + " " + a[i+1] + " ");
//         a[i] = a[i+1];
//     }
// }

// 8 Task

// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for(int i = 0 ; i < n ; i++)
// {
//    a[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i = 0 ; i < n ; i++)
// {
//     if (a[i] % 2 != 0)
//     {
//     Console.Write(i + " ");
//     }
// }

// Task 9

// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];
// for (int i = 0 ; i < n ; i++)
// {
//      a[i] = Convert.ToInt32(Console.ReadLine());
// }

// int a1 = Convert.ToInt32(Console.ReadLine());
// int b1 = Convert.ToInt32(Console.ReadLine());

// for(int i = a1 ; i <= b1 ; i++)
// {
//     if(a[i] % 2 != 0)
//     {
//     Console.Write(a[i] + " ");
//     }
// }

// Task 10

// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for(int i = 0 ; i < n ; i++)
// {
//    a[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i = 0 ; i < n ; i++)
// {
//     if(a[i] % 2 != 0)
//     {
//        int a1 = a[i]*a[i];
//        Console.Write(a1 + " ");
//     }
// }