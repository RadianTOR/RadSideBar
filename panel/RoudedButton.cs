// Created by Visual Studio 2022
// User: Amirzyanov M. H.( RadianTOR )
// Date: 2026
//
// Copyright (c) Amirzyanov M.H. ( amagsum@gmail.com ) All rights reserved.

using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace panel
{
    /// <summary>
    /// Description of RoudedButton.
    /// </summary>
    public class RoudedButton : Button
    {
        public IntPtr hrgn;

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        public static extern IntPtr CreateRoundRectRgn
        (
            int nLeftRect,      // x-coordinate of upper-left corner
            int nTopRect,       // y-coordinate of upper-left corner
            int nRightRect,     // x-coordinate of lower-right corner
            int nBottomRect,    // y-coordinate of lower-right corner
            int nWidthEllipse,  // height of ellipse
            int nHeightEllipse  // width of ellipse
        );

        /*        protected override void OnPaint(System.Windows.Forms.PaintEventArgs e)
                {
                   //hrgn = CreateRoundRectRgn(0,0,this.Width,this.Height,2,2);
                   //if (hrgn == IntPtr.Zero) 
                   //{ 
                        //Marshal.FreeHGlobal(hrgn);
                        //GC.Collect();
                   // 	return;   	        		
                   //}
                   //this.Region = System.Drawing.Region.FromHrgn(hrgn);

                   //finally

                   //new System.Drawing.Region(grPath);
                    base.OnPaint(e);   	        	

                }*/
    }
}
