namespace ProbablyHelpful
{
    public static class HelpfulInventoryHelper
    {
        public static int GetRotation(GameItem item)
        {
            if (item == null) return 0;
            if (ItemMouseDragHandler.current?.IsDraggingItem == true)
            {
                var heldItem = ItemMouseDragHandler.current.GetCurrentItem() as GameItem;
                if (ReferenceEquals(heldItem, item))
                {
                    var heldElement = heldItem as GameItemElement;
                    if (heldElement?.tempShape != null) return heldElement.tempShape.orientation;
                    if (heldItem.shape != null) return heldItem.shape.orientation;
                }
            }

            if (item.shape != null) return item.shape.orientation;
            return item.modifiedShape.orientation;
        }
        public static bool IsRotated(GameItem item) => GetRotation(item) %2 != 0;
        public static bool TryPlaceNearRect(GameItem item, GridShape slot, GameInventory inventory)
        {
            const int maxRadius = 8;
            if (item == null || item.modifiedShape == null || slot == null || inventory == null) return false;

            var orientedShape = new GridShapeBuilder(item.modifiedShape)
                .SetTransform(0, 0, slot.flipped, slot.orientation);
            var w = orientedShape.globalWidth;
            var h = orientedShape.globalHeight;
            if (w <= 0 || h <= 0) return false;
            var originMinX = slot.minX;
            var originMinY = slot.minY;
            var originMaxX = slot.maxX;
            var originMaxY = slot.maxY;

            var insideMaxX = originMaxX - w + 1;
            var insideMaxY = originMaxY - h + 1;
            if (insideMaxX >= originMinX && insideMaxY >= originMinY)
            {
                for (var y = originMinY; y <= insideMaxY; y++)
                {
                    for (var x = originMinX; x <= insideMaxX; x++)
                    {
                        GridShape candidateShape = new GridShapeBuilder(item.modifiedShape)
                            .SetTransform(x, y, slot.flipped, slot.orientation);

                        bool fullyInside = true;
                        for (var cy = candidateShape.minY; cy <= candidateShape.maxY && fullyInside; cy++)
                        {
                            for (var cx = candidateShape.minX; cx <= candidateShape.maxX; cx++)
                            {
                                if (candidateShape.Get(cx, cy) > 0 && slot.Get(cx, cy) == 0)
                                {
                                    fullyInside = false;
                                    break;
                                }
                            }
                        }

                        if (!fullyInside) continue;

                        var candidateSlot = inventory.TryInventorySlot(item, candidateShape);
                        if (candidateSlot?.numTransfer > 0)
                        {
                            candidateSlot.AcceptUnchecked();
                            return true;
                        }
                    }
                }
            }

            for (var r = 0; r <= maxRadius; r++)
            {
                // Above / below the original rectangle.
                for (var x = originMinX - r; x <= originMaxX + r; x++)
                {
                    var yAbove = originMinY - h - r;
                    var yBelow = originMaxY + 1 + r;

                    var aboveShape = new GridShapeBuilder(item.modifiedShape)
                        .SetTransform(x, yAbove, slot.flipped, slot.orientation);
                    var aboveSlot = inventory.TryInventorySlot(item, aboveShape);
                    if (aboveSlot?.numTransfer > 0)
                    {
                        aboveSlot.AcceptUnchecked();
                        return true;
                    }

                    var belowShape = new GridShapeBuilder(item.modifiedShape)
                        .SetTransform(x, yBelow, slot.flipped, slot.orientation);
                    var belowSlot = inventory.TryInventorySlot(item, belowShape);
                    if (belowSlot?.numTransfer > 0)
                    {
                        belowSlot.AcceptUnchecked();
                        return true;
                    }
                }

                // Left / right of the original rectangle.
                for (var y = originMinY - r; y <= originMaxY + r; y++)
                {
                    var xLeft = originMinX - w - r;
                    var xRight = originMaxX + 1 + r;

                    var leftShape = new GridShapeBuilder(item.modifiedShape)
                        .SetTransform(xLeft, y, slot.flipped, slot.orientation);
                    var leftSlot = inventory.TryInventorySlot(item, leftShape);
                    if (leftSlot?.numTransfer > 0)
                    {
                        leftSlot.AcceptUnchecked();
                        return true;
                    }

                    var rightShape = new GridShapeBuilder(item.modifiedShape)
                        .SetTransform(xRight, y, slot.flipped, slot.orientation);
                    var rightSlot = inventory.TryInventorySlot(item, rightShape);
                    if (rightSlot?.numTransfer > 0)
                    {
                        rightSlot.AcceptUnchecked();
                        return true;
                    }
                }
            }

            return false;
        }
    }
}