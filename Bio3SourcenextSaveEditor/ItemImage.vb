Imports System.IO
Imports System.Reflection
Imports System.Windows
Imports System.Windows.Media
Imports System.Windows.Media.Imaging

''' <summary>
''' UI-specific drawing helpers for item images. This file was moved from the Library project
''' into the UI project so the Library can remain platform-agnostic.
''' </summary>
Public Module ItemImage
    Private _atlas As ImageSource

    Public Function GetItemImageAtlas() As ImageSource
        If _atlas Is Nothing Then
            Dim bitmap As New BitmapImage()
            Dim atlasStream As IO.Stream = OpenItemAtlasStream()
            If atlasStream Is Nothing Then
                Throw New FileNotFoundException("Embedded item atlas (26073.png) not found in the editor's resources.")
            End If

            bitmap.BeginInit()
            Using atlasStream
                bitmap.StreamSource = atlasStream
                bitmap.CacheOption = BitmapCacheOption.OnLoad
                bitmap.EndInit()
            End Using

            _atlas = bitmap
        End If
        Return _atlas
    End Function

    ''' <summary>
    ''' Opens the item atlas (26073.png), which is embedded in this editor and not in the Library package.
    ''' Returns Nothing if the resource can't be found.
    ''' </summary>
    Private Function OpenItemAtlasStream() As IO.Stream
        Dim asm = GetType(ItemImage).Assembly
        For Each n In asm.GetManifestResourceNames()
            If n.EndsWith("26073.png", StringComparison.OrdinalIgnoreCase) Then Return asm.GetManifestResourceStream(n)
        Next
        Return Nothing
    End Function

    Function GetItemImageRectangle(itemIndex As Integer) As Int32Rect
        If itemIndex < 0 Then itemIndex = 0
        Dim columns As Integer = 7
        Dim rows As Integer = 18
        Dim atlasWidth As Integer = 784
        Dim atlasHeight As Integer = 1296
        Dim itemWidth As Integer = atlasWidth \ columns
        Dim itemHeight As Integer = atlasHeight \ rows
        Dim col As Integer = itemIndex Mod columns
        Dim row As Integer = itemIndex \ columns
        Return New Int32Rect(col * itemWidth, row * itemHeight, itemWidth, itemHeight)
    End Function

    Public Function GetItemImage(itemIndex As Integer) As ImageSource
        Dim atlas As ImageSource = GetItemImageAtlas()
        Dim rect As Int32Rect = GetItemImageRectangle(itemIndex)
        Dim croppedBitmap As New CroppedBitmap(DirectCast(atlas, BitmapSource), rect)
        Return croppedBitmap
    End Function

    Public Function DrawEmptyItem() As DrawingVisual
        Dim drawingVisual As New DrawingVisual()
        Dim itemImage = GetItemImage(RE3.Sourcenext.SaveFile.ItemImage.ItemIDToImageIndex(RE3.Sourcenext.SaveFile.ItemID.Empty))
        Using drawingContext As DrawingContext = drawingVisual.RenderOpen()
            Dim rect As New Rect(0, 0, itemImage.Width, itemImage.Height)
            rect.Inflate(-1, -1)
            Dim borderBrush As New SolidColorBrush(Colors.Gray)
            Dim fillBrush As New SolidColorBrush(Colors.DarkBlue)
            drawingContext.DrawRectangle(fillBrush, New Pen(borderBrush, 2), rect)
        End Using
        drawingVisual.Transform = New ScaleTransform(2, 2)
        Return drawingVisual
    End Function

    Public Function DrawItem(i As RE3.Sourcenext.SaveFile.Item) As DrawingVisual
        If i.ID = RE3.Sourcenext.SaveFile.ItemID.Empty Then Return DrawEmptyItem()
        Dim itemImage = GetItemImage(RE3.Sourcenext.SaveFile.ItemImage.ItemIDToImageIndex(i.ID))
        Dim drawingVisual As New DrawingVisual()
        Using DrawingContext As DrawingContext = drawingVisual.RenderOpen()
            DrawingContext.DrawImage(itemImage, New Rect(0, 0, itemImage.Width, itemImage.Height))
            Dim shouldDrawAmmo As Boolean = i.Attribute <> RE3.Sourcenext.SaveFile.ItemAttribute.NoAmmoDisplay
            If shouldDrawAmmo Then
                Dim foregroundColor As SolidColorBrush = Brushes.White

                If CInt(i.Attribute) = 18 Then
                    i.Attribute = RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayPercentageGreen
                ElseIf CInt(i.Attribute) = 22 Then
                    i.Attribute = RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayPercentageRed
                End If

                Select Case i.Attribute
                    Case RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayInfiniteBlue, RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayBlue, RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayPercentageBlue
                        foregroundColor = Brushes.Blue
                    Case RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayInfiniteRed, RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayRed, RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayPercentageRed
                        foregroundColor = Brushes.Red
                    Case RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayInfiniteGreen, RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayGreen, RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayPercentageGreen
                        foregroundColor = Brushes.Green
                End Select

                Dim text As String = ""
                Dim fontSize As Double = 10
                Dim textPoint As Point = New Point(itemImage.Width, itemImage.Height)

                Select Case i.Attribute
                    Case RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayInfiniteBlue, RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayInfiniteRed, RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayInfiniteGreen
                        text = "∞"
                        fontSize = 18
                        textPoint.Y += 6
                    Case RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayPercentageBlue, RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayPercentageGreen, RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayPercentageRed
                        text = $"{i.Ammo}%"
                    Case RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayBlue, RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayRed, RE3.Sourcenext.SaveFile.ItemAttribute.AmmoDisplayGreen
                        text = i.Ammo.ToString()
                    Case Else
                        text = i.Ammo.ToString()
                End Select

                If Not String.IsNullOrEmpty(text) Then
                    Dim textToDraw = New FormattedText(text,
                        Globalization.CultureInfo.InvariantCulture,
                        FlowDirection.LeftToRight,
                        New Typeface("Arial"),
                        fontSize,
                        foregroundColor,
                        VisualTreeHelper.GetDpi(drawingVisual).PixelsPerDip)
                    textPoint.X -= textToDraw.Width + 4
                    textPoint.Y -= textToDraw.Height + 4
                    DrawingContext.DrawText(textToDraw, textPoint)
                End If
            End If
        End Using
        drawingVisual.Transform = New ScaleTransform(2, 2)
        Return drawingVisual
    End Function
End Module
