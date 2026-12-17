class Solution:
    def hasDuplicate(self, nums: List[int]) -> bool:
        while(len(nums)>0):
            for i in range(1, len(nums)):
                if (nums[0] == nums[i]):
                    return True
                else:
                    pass
            nums.pop(0)
            
        return False