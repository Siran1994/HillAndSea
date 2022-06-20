#### Action Generic

Package Manager
{
    "dependencies": {
      "com.fluid.behavior-tree": "https://github.com/ashblue/fluid-behavior-tree.git#nightly"
    }
}

## Sequence
``` c#
.Sequence() //顺序执行
    .Do("Custom Action", () \=> {
        return TaskStatus.Success;
    })
.End()

.Sequence()//Sequence 所有执行的Action都要返回Sucess,否则将返回父节点
    .Do(() => { return TaskStatus.Success; })
    .Do(() => { return TaskStatus.Failure; })
	//以下代码不会执行
    .Do(() => { return TaskStatus.Success; })

```

## Selector
``` c#
.Selector()//顺序执行 Selector 运行到成功即返回
	.Do(() => { Debug.Log("a"); return TaskStatus.Failure; })
	.Do(() => { Debug.Log("b"); return TaskStatus.Success; })
	//以下代码不会执行
	.Do(() => { Debug.Log("c"); return TaskStatus.Success; })

.SelectorRandom()//将节点打乱执行，运行到成功即返回
	.Do(() => { Debug.Log("a"); return TaskStatus.Failure; })
	.Do(() => { Debug.Log("b"); return TaskStatus.Success; })
	.Do(() => { Debug.Log("c"); return TaskStatus.Failure; })

```

## Parallel
``` c#
.Parallel() //同步运行 直到返回Success为止 ，返回Failure将返回到父节点
    // Both of these tasks will run every frame
    .Do(() => { return TaskStatus.Continue; })
    .Do(() => { return TaskStatus.Continue; })
```

## Change Return
``` c#

//直接修改返回值
.Decorator("Return Success", child \=> {
        child.Update();
        return TaskStatus.Success;
    })
.End()

.Inverter()//逆转节点返回值，Failure变Success
	.Do(() => { Debug.Log("a"); return TaskStatus.Failure; })
.End()

.ReturnSuccess()//返回值永远是Success
.End()

.ReturnFailure()//返回值永远是Failure
.End()

.RepeatForever()//返回Continue，在这节点会一直执行
	.Do(() => { return TaskStatus.Failure; })
.End()

.RepeatUntilFailure()//重复执行，直到失败才继续，返回Failure
.RepeatUntilSuccess()//重复执行，直到成功才继续，返回Success
```

## Wait
``` c#
	//等待1帧
    .Wait(1)
	//等待2.5秒
    .WaitTime(2.5f)
```

## Condition
``` c#
//满足条件才执行
.Condition("Custom", () => {
        return true;
    })
```

## Random
``` c#
10%的概率继续
.RandomChance(1, 10)
```

## Splice
``` c#
Splice(Behavior Tree)//嵌入另一个行为树

```

# Custom Node Extension

## Action
``` c#
//create a new action
using CleverCrow.Fluid.BTs.Tasks;
using CleverCrow.Fluid.BTs.Tasks.Actions;
using UnityEngine;
using UnityEngine.AI;

public class AgentDestination : ActionBase {
    private NavMeshAgent _agent;
    public Transform target;
    protected override void OnInit () {
        _agent = Owner.GetComponent<NavMeshAgent>();
    }
    protected override void OnStart () { }
    protected override TaskStatus OnUpdate () {
        _agent.SetDestination(target.position);
        return TaskStatus.Success;
    }
	protected override void OnExit () { }
}

//new AgentDestination action

using CleverCrow.Fluid.BTs.Trees;
public static class BehaviorTreeBuilderExtensions {
    public static BehaviorTreeBuilder AgentDestination (this BehaviorTreeBuilder builder, string name, Transform target) {
        return builder.AddNode(new AgentDestination {
            Name = name,
            target = target,
        });
    }
}

```

## Conditions
``` c#
using UnityEngine;
using CleverCrow.Fluid.BTs.Tasks;

public class CustomCondition : ConditionBase {
    protected override void OnInit () {
    }
    protected override void OnStart () { }
    protected override bool OnUpdate () {
        Debug.Log(Owner.name);
        return true;
    }
    protected override void OnExit () {
    }
}

using CleverCrow.Fluid.BTs.Trees;
public static class BehaviorTreeBuilderExtensions {
    public static BehaviorTreeBuilder CustomCondition (this BehaviorTreeBuilder builder, string name = "My Condition") {
        return builder.AddNode(new CustomCondition {
            Name = name,
        });
    }
}

```

## Sequence
``` c#
using CleverCrow.Fluid.BTs.TaskParents.Composites;
using CleverCrow.Fluid.BTs.Tasks;
public class CustomSequence : CompositeBase {
    protected override TaskStatus OnUpdate () {            
        for (var i = ChildIndex; i < Children.Count; i++) {
            var child = Children[ChildIndex];
            var status = child.Update();
            if (status != TaskStatus.Success) {
                return status;
            }
            ChildIndex++;
        }
        return TaskStatus.Success;
    }
}

using CleverCrow.Fluid.BTs.Trees;
public static class BehaviorTreeBuilderExtensions {
    public static BehaviorTreeBuilder CustomSequence (this BehaviorTreeBuilder builder, string name = "My Sequence") {
        return builder.ParentTask<CustomSequence>(name);
    }
}

```


## Decorators
``` c#
using CleverCrow.Fluid.BTs.Decorators;
using CleverCrow.Fluid.BTs.Tasks;

public class CustomInverter : DecoratorBase {
    protected override TaskStatus OnUpdate () {
        if (Child == null) {
            return TaskStatus.Success;
        }
        var childStatus = Child.Update();
        var status = childStatus;
        switch (childStatus) {
            case TaskStatus.Success:
                status = TaskStatus.Failure;
                break;
            case TaskStatus.Failure:
                status = TaskStatus.Success;
                break;
        }
        return status;
    }
}

using CleverCrow.Fluid.BTs.Trees;
public static class BehaviorTreeBuilderExtensions {
    public static BehaviorTreeBuilder CustomInverter (this BehaviorTreeBuilder builder, string name = "My Inverter") {
        return builder.ParentTask<CustomInverter>(name);
    }
}

```