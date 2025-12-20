using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Core.GameStateController;
using Core.GameStateController.Utilities;
using Inventory.Interfaces;
using Items;
using UnityEngine;

namespace Inventory
{
    public class InventoryController : MonoBehaviour, IInventoryController
    {
        [SerializeField] private KeyCode openInventoryKey = KeyCode.Tab;
        [SerializeField] private int maxSlots = 20;

        public int MaxSlots => maxSlots;

        private readonly List<ItemStack> _stacks = new();
        public IReadOnlyList<ItemStack> Stacks => _stacks;
        
        public event Action OnInventoryChanged;

        private GameStateController _stateController;
        
        public void Construct(GameStateController stateController)
        {
            _stateController = stateController;
        }
        
        private void Update()
        {
            if (Input.GetKeyDown(openInventoryKey))
            {
                _stateController.SetState(_stateController.CurrentState == GameState.Inventory
                    ? GameState.Gameplay
                    : GameState.Inventory);
            }
        }

        #region Checks

        public bool CanAdd(ItemData item)
        {
            if(!item)
                return false;
            
            return _stacks.Count < maxSlots 
                   || _stacks.Any(i => i.Data == item);
        }
        
        public bool CanAddStack() => _stacks.Count < maxSlots;

        public bool Contains(ItemData item) => _stacks.Any(i => i.Data == item);
        
        public bool Contains(ItemData item, int amount)
        {
            return _stacks
                       .Where(stack => stack.Data == item)
                       .Sum(stack => stack.Amount) 
                   >= amount;
        }

        #endregion

        #region Addition

        public void AddItem(ItemData item, int count = 1)
        {
            if (!CanAdd(item))
                throw new InvalidOperationException("Cannot add item to inventory");
            
            ItemStack existing = _stacks.FirstOrDefault(i => i.Data == item);

            if (existing != null)
            {
                existing.Add(count);   
            }
            else
            {
                _stacks.Add(new ItemStack(item, count));
                OnInventoryChanged?.Invoke();
            }
        }
        
        public void AddItemToStack(ItemStack stack, int count = 1)
        {
            if(stack == null)
                throw new InvalidOperationException("Stack is not defined");
            
            stack.Add(count);
        }

        public void AddStack(ItemStack stack)
        {
            if(stack == null || !CanAddStack())
                throw new InvalidOperationException("Cannot add stack to inventory");
            
            _stacks.Add(stack);
            
            OnInventoryChanged?.Invoke();
        }

        #endregion

        #region Removing

        public bool RemoveItem(ItemData item, int count = 1)
        {
            if (!item || !Contains(item))
                return false;
                    
            ItemStack stack = GetStackByItem(item);

            return RemoveItemFromStack(stack, count);
        }

        public bool RemoveItemFromStack(ItemStack stack, int count = 1)
        {
            if (stack == null)
                return false;
                    
            stack.Remove(count);

            if (stack.Amount > 0) 
                return true;
                    
            _stacks.Remove(stack);   
            OnInventoryChanged?.Invoke();
                    
            return true;
        }

        public void RemoveStack(ItemStack stack)
        {
            if(stack == null || !_stacks.Contains(stack))
                throw new InvalidOperationException("Can't remove stack");
                    
            _stacks.Remove(stack);
            OnInventoryChanged?.Invoke();
        }

        #endregion

        private ItemStack GetStackByItem(ItemData stack)
        {
            return _stacks.FirstOrDefault(item => item.Data == stack);
        }
    }   
}
